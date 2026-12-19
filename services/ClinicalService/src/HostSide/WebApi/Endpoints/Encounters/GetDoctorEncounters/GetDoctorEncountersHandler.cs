using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Queries.GetDoctorEncounters;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Enums;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.GetDoctorEncounters;

/// <summary>
///     Handles HTTP requests for <see cref="GetDoctorEncountersEndpoint"/>.
/// </summary>
public static class GetDoctorEncountersHandler
{
    /// <summary>
    ///     Returns a page of encounters conducted by the current doctor, newest first.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromQuery] EncounterStatus? status,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var query = new GetDoctorEncountersQuery(
            userId,
            status,
            pageNumber ?? 1,
            pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}