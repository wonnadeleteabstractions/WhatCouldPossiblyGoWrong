using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.MarkAllergyAsEnteredInError;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.MarkAllergyAsEnteredInError;

/// <summary>
///     Handles HTTP requests for <see cref="MarkAllergyAsEnteredInErrorEndpoint"/>.
/// </summary>
public static class MarkAllergyAsEnteredInErrorHandler
{
    /// <summary>
    ///     Marks an allergy as recorded by mistake.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromRoute] Guid allergyId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new MarkAllergyAsEnteredInErrorCommand(
            patientId,
            userId,
            allergyId);

        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}