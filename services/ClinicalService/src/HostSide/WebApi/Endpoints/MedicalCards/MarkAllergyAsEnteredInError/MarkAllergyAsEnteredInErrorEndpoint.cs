using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.MarkAllergyAsEnteredInError;

/// <summary>
///     Maps the endpoint: marks an allergy as recorded by mistake.
/// </summary>
public sealed class MarkAllergyAsEnteredInErrorEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.MarkAllergyAsEnteredInError, MarkAllergyAsEnteredInErrorHandler.Handle)
            .WithName(EndpointName.MarkAllergyAsEnteredInError)
            .WithTags(EndpointTag.MedicalCards)
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}