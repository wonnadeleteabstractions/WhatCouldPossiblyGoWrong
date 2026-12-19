using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.CreateMedicalCard;

/// <summary>
///     Maps the endpoint: opens a medical card for the current user (returns the existing one if it is already open).
/// </summary>
public sealed class CreateMedicalCardEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.CreateMedicalCard, CreateMedicalCardHandler.Handle)
            .WithName(EndpointName.CreateMedicalCard)
            .WithTags(EndpointTag.MedicalCards)
            .Produces<MedicalCardResponse>()
            .RequireAuthorization();
    }
}