using System.Net;
using Microsoft.Extensions.Logging;
using Polly.CircuitBreaker;
using Polly.Timeout;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Integration;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Clients;

/// <summary>
///     Reads clinical records over the ClinicalService REST API, forwarding the user token.
/// </summary>
public sealed class HttpClinicalRecordsClient(
    HttpClient httpClient,
    ILogger<HttpClinicalRecordsClient> logger) : IClinicalRecordsClient
{
    /// <inheritdoc />
    public Task<MedicalCardResponse> GetMedicalCardAsync(Guid patientId, CancellationToken cancellationToken) =>
        GetAsync<MedicalCardResponse>(
            $"patients/{patientId}/medical-card",
            () => new NotFoundException($"The patient {patientId} does not have a medical card."),
            cancellationToken);

    /// <inheritdoc />
    public Task<EncounterResponse> GetEncounterAsync(Guid encounterId, CancellationToken cancellationToken) =>
        GetAsync<EncounterResponse>(
            $"encounters/{encounterId}",
            () => new NotFoundException($"Encounter {encounterId} was not found."),
            cancellationToken);

    /// <inheritdoc />
    public Task<ReferralResponse> GetReferralAsync(Guid referralId, CancellationToken cancellationToken) =>
        GetAsync<ReferralResponse>(
            $"referrals/{referralId}",
            () => new NotFoundException($"Referral {referralId} was not found for this patient."),
            cancellationToken);

    private async Task<T> GetAsync<T>(
        string path,
        Func<NotFoundException> notFound,
        CancellationToken cancellationToken)
    {
        using var response = await SendAsync(path, cancellationToken);

        switch (response.StatusCode)
        {
            case HttpStatusCode.OK:
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
                    ?? throw new InvalidOperationException($"ClinicalService returned an empty body for GET {path}.");

            case HttpStatusCode.NotFound:
                throw notFound();

            case HttpStatusCode.Forbidden:
                throw new ForbiddenException("You do not have access to this patient's medical records.");

            case HttpStatusCode.Unauthorized:
                throw new UnauthorizedException("The access token was rejected by the clinical service.");

            default:
                logger.LogWarning(
                    "ClinicalService responded {StatusCode} to GET {Path} after all retries",
                    (int)response.StatusCode, path);

                throw new ExternalUnavailableException(
                    $"The clinical service responded {(int)response.StatusCode}. Please try again later.");
        }
    }

    /// <summary>
    ///     Sends the request through the resilience pipeline; once it gives up, the failure becomes 503 or 408.
    /// </summary>
    private async Task<HttpResponseMessage> SendAsync(string path, CancellationToken cancellationToken)
    {
        try
        {
            return await httpClient.GetAsync(path, cancellationToken);
        }
        catch (BrokenCircuitException exception)
        {
            logger.LogWarning(exception, "ClinicalService circuit is open, GET {Path} rejected", path);
            throw new ExternalUnavailableException("The clinical service is temporarily unavailable. Please try again later.");
        }
        catch (Exception exception) when (exception is TimeoutRejectedException
                                          or TaskCanceledException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "ClinicalService did not respond to GET {Path} in time", path);
            throw new ExternalTimeoutException("The clinical service did not respond in time.");
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "ClinicalService is unreachable, GET {Path} failed", path);
            throw new ExternalUnavailableException("The clinical service is unavailable. Please try again later.");
        }
    }
}