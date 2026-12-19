using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.MarkEncounterAsEnteredInError;

/// <summary>
///     Maps the endpoint: marks the encounter as created by mistake.
/// </summary>
public sealed class MarkEncounterAsEnteredInErrorEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.MarkEncounterAsEnteredInError, MarkEncounterAsEnteredInErrorHandler.Handle)
            .WithName(EndpointName.MarkEncounterAsEnteredInError)
            .WithTags(EndpointTag.Encounters)
            .Produces<EncounterResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}