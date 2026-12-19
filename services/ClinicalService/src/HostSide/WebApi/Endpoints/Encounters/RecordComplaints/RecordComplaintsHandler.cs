using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordComplaints;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.RecordComplaints;

/// <summary>
///     Handles HTTP requests for <see cref="RecordComplaintsEndpoint"/>.
/// </summary>
public static class RecordComplaintsHandler
{
    /// <summary>
    ///     Records the patient's complaints.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid encounterId,
        [FromBody] UpdateEncounterTextRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new RecordComplaintsCommand(
            encounterId,
            userId,
            request.Value);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}