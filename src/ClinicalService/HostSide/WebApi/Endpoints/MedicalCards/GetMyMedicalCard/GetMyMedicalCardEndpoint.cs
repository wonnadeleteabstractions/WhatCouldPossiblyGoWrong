using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.GetMyMedicalCard;

/// <summary>
///     Maps the endpoint: returns the medical card of the current user, with access grants.
/// </summary>
public sealed class GetMyMedicalCardEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetMyMedicalCard, GetMyMedicalCardHandler.Handle)
            .WithName(EndpointName.GetMyMedicalCard)
            .WithTags(EndpointTag.MedicalCards)
            .Produces<MedicalCardResponse>()
            .RequireAuthorization();
    }
}