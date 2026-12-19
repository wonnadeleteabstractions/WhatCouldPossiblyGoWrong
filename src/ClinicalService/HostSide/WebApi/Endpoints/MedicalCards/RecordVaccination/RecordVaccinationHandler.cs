using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordVaccination;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.RecordVaccination;

/// <summary>
///     Handles HTTP requests for <see cref="RecordVaccinationEndpoint"/>.
/// </summary>
public static class RecordVaccinationHandler
{
    /// <summary>
    ///     Records an administered vaccination.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromBody] RecordVaccinationRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new RecordVaccinationCommand(
            patientId,
            userId,
            request.Vaccine,
            request.Dose,
            request.AdministeredAt);

        var response = await sender.Send(command, cancellationToken);

        return Results.Ok(response);
    }
}