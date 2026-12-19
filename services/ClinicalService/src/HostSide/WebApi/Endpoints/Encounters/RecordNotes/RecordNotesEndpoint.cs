using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.RecordNotes;

/// <summary>
///     Maps the endpoint: records the doctor's clinical notes.
/// </summary>
public sealed class RecordNotesEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(Routes.RecordNotes, RecordNotesHandler.Handle)
            .WithName(EndpointName.RecordNotes)
            .WithTags(EndpointTag.Encounters)
            .Produces<EncounterResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}