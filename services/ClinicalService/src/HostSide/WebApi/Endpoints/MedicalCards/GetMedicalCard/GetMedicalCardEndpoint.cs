using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.GetMedicalCard;

/// <summary>
///     Maps the endpoint: returns a patient's medical card (the patient or a practitioner with active access).
/// </summary>
public sealed class GetMedicalCardEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetMedicalCard, GetMedicalCardHandler.Handle)
            .WithName(EndpointName.GetMedicalCard)
            .WithTags(EndpointTag.MedicalCards)
            .Produces<MedicalCardResponse>()
            .RequireAuthorization();
    }
}