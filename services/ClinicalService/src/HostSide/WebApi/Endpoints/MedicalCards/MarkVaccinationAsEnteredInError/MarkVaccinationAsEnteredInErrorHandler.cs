using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkVaccinationAsEnteredInError;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.MarkVaccinationAsEnteredInError;

/// <summary>
///     Handles HTTP requests for <see cref="MarkVaccinationAsEnteredInErrorEndpoint"/>.
/// </summary>
public static class MarkVaccinationAsEnteredInErrorHandler
{
    /// <summary>
    ///     Marks a vaccination as recorded by mistake.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromRoute] Guid vaccinationId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new MarkVaccinationAsEnteredInErrorCommand(
            patientId,
            userId,
            vaccinationId);

        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}