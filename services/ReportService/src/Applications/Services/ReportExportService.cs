using System.Text.Json;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Options;
using WhatCouldPossiblyGoWrong.ReportService.Applications.Services.Reports;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Mappers;
using WhatCouldPossiblyGoWrong.ReportService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Enums;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.ReportService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Repositories;

namespace WhatCouldPossiblyGoWrong.ReportService.Applications.Services;

/// <summary>
///     PDF reports of clinical records.
/// </summary>
public sealed class ReportExportService(
    IRepository<ReportExport, Guid> reportExportRepository,
    IClinicalRecordsClient clinicalRecordsClient,
    IDocumentTemplateProvider documentTemplateProvider,
    IPdfFormRenderer pdfFormRenderer,
    IReportFileStorage reportFileStorage,
    IOptions<ReportOptions> reportOptions,
    ILogger<ReportExportService> logger) : IReportExportService
{
    private const string FinishedEncounterStatus = "Finished";

    private readonly ReportOptions _options = reportOptions.Value;

    /// <inheritdoc />
    public async Task<ReportExportResponse> RequestAsync(
        Guid patientId,
        Guid requesterId,
        ReportType type,
        Guid? subjectId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var source = await LoadSourceAsync(patientId, type, subjectId, cancellationToken);

        var export = ReportExport.Request(
            Guid.CreateVersion7(),
            patientId,
            requesterId,
            type,
            subjectId,
            source.Serialize(),
            now);

        await reportExportRepository.CreateAsync(export, cancellationToken);

        logger.LogInformation(
            "Report export {ExportId}: user {RequesterId} requested a {ReportType} report of patient {PatientId}, subject {SubjectId}",
            export.Id, requesterId, type, patientId, subjectId);

        return export.ToResponse();
    }

    /// <inheritdoc />
    public async Task<ReportDownloadResponse> GetAsync(
        Guid exportId,
        Guid requesterId,
        DateTimeOffset requestedAt,
        CancellationToken cancellationToken)
    {
        var id = ReportExportId.Of(exportId);

        var export = await reportExportRepository
            .AsQueryable()
            .AsNoTracking()
            .Where(e => e.Id == id)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Report export {exportId} was not found.");

        var patientId = export.PatientId.Value;

        if (requesterId != patientId && requesterId != export.RequestedBy.Value)
        {
            throw new NotFoundException($"Report export {exportId} was not found.");
        }

        string? downloadUrl = null;

        if (export.IsReady)
        {
            await LoadSourceAsync(patientId, export.Type, export.SubjectId?.Value, cancellationToken);

            downloadUrl = await reportFileStorage.GetDownloadUrlAsync(export.FileId!.Value.Value, cancellationToken);

            logger.LogInformation(
                "Report export {ExportId}: user {RequesterId} downloaded the {ReportType} report of patient {PatientId}",
                export.Id, requesterId, export.Type, patientId);
        }

        return new ReportDownloadResponse(export.ToResponse(), downloadUrl);
    }

    /// <inheritdoc />
    public async Task<ReportExportResponse?> GenerateAsync(
        Guid exportId,
        DateTimeOffset requestedAt,
        CancellationToken cancellationToken)
    {
        var id = ReportExportId.Of(exportId);

        var export = await reportExportRepository
            .AsQueryable()
            .AsTracking()
            .Where(e => e.Id == id)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Report export {exportId} was not found.");

        if (export.Status is not ReportExportStatus.Pending)
        {
            logger.LogInformation(
                "Report export {ExportId} is already {Status}, generation skipped",
                export.Id, export.Status);

            return null;
        }

        try
        {
            var fields = BuildFields(export, requestedAt);
            var template = await documentTemplateProvider.GetAsync(ReportTemplates.TemplateOf(export.Type), cancellationToken);
            var pdf = pdfFormRenderer.Render(template, fields);

            var fileId = await reportFileStorage.UploadAsync(
                ReportTemplates.FileNameOf(export.Type, export.Id.Value),
                ReportTemplates.ContentType,
                pdf,
                export.RequestedBy.Value,
                cancellationToken);

            export.MarkReady(fileId, requestedAt);

            logger.LogInformation(
                "Report export {ExportId}: {ReportType} report generated with {Size} bytes, file {FileId}",
                export.Id, export.Type, pdf.Length, fileId);
        }
        catch (Exception exception) when (IsPermanent(exception))
        {
            logger.LogWarning(exception,
                "Report export {ExportId}: {ReportType} report cannot be generated",
                export.Id, export.Type);

            export.MarkFailed(DescribeFailure(exception), requestedAt);
        }

        await reportExportRepository.UpdateAsync(export, cancellationToken);
        return export.ToResponse();
    }

    /// <inheritdoc />
    public async Task FailAsync(
        Guid exportId,
        string reason,
        DateTimeOffset failedAt,
        CancellationToken cancellationToken)
    {
        var id = ReportExportId.Of(exportId);

        var export = await reportExportRepository
            .AsQueryable()
            .AsTracking()
            .Where(e => e.Id == id)
            .SingleOrDefaultAsync(cancellationToken);

        if (export is not { Status: ReportExportStatus.Pending })
        {
            return;
        }

        export.MarkFailed(Truncate(reason), failedAt);
        await reportExportRepository.UpdateAsync(export, cancellationToken);

        logger.LogWarning(
            "Report export {ExportId}: {ReportType} report failed after all retries: {Reason}",
            export.Id, export.Type, reason);
    }

    private async Task<ReportSourceData> LoadSourceAsync(
        Guid patientId,
        ReportType type,
        Guid? subjectId,
        CancellationToken cancellationToken)
    {
        switch (type)
        {
            case ReportType.MedicalCard:
                var medicalCard = await clinicalRecordsClient.GetMedicalCardAsync(patientId, cancellationToken);

                return new ReportSourceData(MedicalCard: medicalCard);

            case ReportType.VisitSummary:
                var encounterId = RequireSubject(subjectId);
                var encounter = await clinicalRecordsClient.GetEncounterAsync(encounterId, cancellationToken);

                if (encounter.PatientId != patientId)
                {
                    throw new NotFoundException($"Encounter {encounterId} was not found.");
                }

                if (encounter.Status != FinishedEncounterStatus)
                {
                    throw new ConflictException("A visit summary is available only for a finished encounter.");
                }

                return new ReportSourceData(Encounter: encounter);

            case ReportType.Referral:
                var referralId = RequireSubject(subjectId);
                var referral = await clinicalRecordsClient.GetReferralAsync(referralId, cancellationToken);

                if (referral.PatientId != patientId)
                {
                    throw new NotFoundException($"Referral {referralId} was not found for this patient.");
                }

                return new ReportSourceData(Referral: referral);

            default:
                throw new ReportException("The specified report type is invalid.");
        }
    }

    private Dictionary<string, string?> BuildFields(
        ReportExport export,
        DateTimeOffset now)
    {
        var exportId = export.Id.Value;
        var source = ReadSource(export);

        return export.Type switch
        {
            ReportType.MedicalCard => ReportFieldsBuilder.MedicalCard(
                source.MedicalCard ?? throw new ReportException($"The source records of report export {exportId} cannot be read."),
                export,
                _options.AppName,
                now),

            ReportType.VisitSummary => ReportFieldsBuilder.VisitSummary(
                source.Encounter ?? throw new ReportException($"The source records of report export {exportId} cannot be read."),
                export,
                _options.AppName,
                now),

            ReportType.Referral => ReportFieldsBuilder.Referral(
                source.Referral ?? throw new ReportException($"The source records of report export {exportId} cannot be read."),
                export,
                _options.AppName,
                now),

            _ => throw new ReportException("The specified report type is invalid.")
        };
    }

    private static ReportSourceData ReadSource(ReportExport export)
    {
        try
        {
            return ReportSourceData.Deserialize(export.Source.Value)
                ?? throw new ReportException($"The source records of report export {export.Id.Value} cannot be read.");
        }
        catch (JsonException)
        {
            throw new ReportException($"The source records of report export {export.Id.Value} cannot be read.");
        }
    }

    private static bool IsPermanent(Exception exception) => exception switch
    {
        RpcException rpc => rpc.StatusCode is StatusCode.NotFound
            or StatusCode.InvalidArgument
            or StatusCode.FailedPrecondition
            or StatusCode.OutOfRange
            or StatusCode.PermissionDenied,
        ReportException or NotFoundException or ReportRenderingException => true,
        _ => false
    };

    private static string DescribeFailure(Exception exception)
    {
        var reason = exception is RpcException rpc ? rpc.Status.Detail : exception.Message;

        return Truncate(reason);
    }

    private static string Truncate(string? reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            return "The report could not be generated.";
        }

        return reason.Length > ReportFailureReason.MaxLength
            ? reason[..ReportFailureReason.MaxLength]
            : reason;
    }

    private static Guid RequireSubject(Guid? subjectId) =>
        subjectId ?? throw new BadRequestException("The ID of the record to generate the report for is required.");
}