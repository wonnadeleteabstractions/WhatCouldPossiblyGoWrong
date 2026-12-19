using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.MarkVaccinationAsEnteredInError;

/// <summary>
///     Maps the endpoint: marks a vaccination as recorded by mistake.
/// </summary>
public sealed class MarkVaccinationAsEnteredInErrorEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.MarkVaccinationAsEnteredInError, MarkVaccinationAsEnteredInErrorHandler.Handle)
            .WithName(EndpointName.MarkVaccinationAsEnteredInError)
            .WithTags(EndpointTag.MedicalCards)
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor),
                nameof(UserRole.Nurse)));
    }
}