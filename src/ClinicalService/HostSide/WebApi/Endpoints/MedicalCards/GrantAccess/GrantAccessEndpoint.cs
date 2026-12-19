using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.GrantAccess;

/// <summary>
///     Maps the endpoint: grants a doctor access to the current user's medical card until the given time.
/// </summary>
public sealed class GrantAccessEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.GrantAccess, GrantAccessHandler.Handle)
            .WithName(EndpointName.GrantAccess)
            .WithTags(EndpointTag.MedicalCards)
            .Produces<AccessGrantResponse>()
            .RequireAuthorization();
    }
}