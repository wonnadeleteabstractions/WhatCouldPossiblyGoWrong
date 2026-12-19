using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.RevokeAccess;

/// <summary>
///     Maps the endpoint: revokes an access grant to the current user's medical card.
/// </summary>
public sealed class RevokeAccessEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete(Routes.RevokeAccess, RevokeAccessHandler.Handle)
            .WithName(EndpointName.RevokeAccess)
            .WithTags(EndpointTag.MedicalCards)
            .Produces<AccessGrantResponse>()
            .RequireAuthorization();
    }
}