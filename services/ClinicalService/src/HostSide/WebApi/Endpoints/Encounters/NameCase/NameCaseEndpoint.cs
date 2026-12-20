using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.NameCase;

/// <summary>
///     Maps the endpoint: names the clinical case.
/// </summary>
public sealed class NameCaseEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(Routes.NameCase, NameCaseHandler.Handle)
            .WithName(EndpointName.NameCase)
            .WithTags(EndpointTag.Encounters)
            .Produces<EncounterResponse>()
            .RequireAuthorization();
    }
}