using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.UpdateAllergyReaction;

/// <summary>
///     Maps the endpoint: updates the reaction and criticality of an allergy.
/// </summary>
public sealed class UpdateAllergyReactionEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(Routes.UpdateAllergyReaction, UpdateAllergyReactionHandler.Handle)
            .WithName(EndpointName.UpdateAllergyReaction)
            .WithTags(EndpointTag.MedicalCards)
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}