using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.ChangeJobTitle;

/// <summary>
///     Handles <see cref="ChangeJobTitleCommand"/>.
/// </summary>
public sealed class ChangeJobTitleCommandHandler(
    IPractitionerService practitionerService) : ICommandHandler<ChangeJobTitleCommand, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        ChangeJobTitleCommand request,
        CancellationToken cancellationToken)
    {
        var response = await practitionerService.ChangeJobTitleAsync(
            request.PractitionerId,
            request.EmploymentId,
            request.JobTitle,
            cancellationToken);

        return response;
    }
}