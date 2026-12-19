using MediatR;
using Microsoft.AspNetCore.Mvc;
using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.SetBloodType;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Requests;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.SetBloodType;

/// <summary>
///     Handles HTTP requests for <see cref="SetBloodTypeEndpoint"/>.
/// </summary>
public static class SetBloodTypeHandler
{
    /// <summary>
    ///     Records the patient's blood type.
    /// </summary>
    public static async Task<IResult> Handle(
        [FromRoute] Guid patientId,
        [FromBody] SetBloodTypeRequest request,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var userId = currentUserSession.GetRequiredUserId();

        var command = new SetBloodTypeCommand(
            patientId,
            userId,
            request.BloodType);

        await sender.Send(command, cancellationToken);

        return Results.Ok();
    }
}