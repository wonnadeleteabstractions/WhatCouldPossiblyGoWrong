using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RenamePractitioner;

/// <summary>
///     Handles <see cref="RenamePractitionerCommand"/>.
/// </summary>
public sealed class RenamePractitionerCommandHandler(
    IPractitionerService practitionerService) : ICommandHandler<RenamePractitionerCommand, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        RenamePractitionerCommand request,
        CancellationToken cancellationToken)
    {
        var response = await practitionerService.RenameAsync(
            request.PractitionerId,
            request.FirstName,
            request.LastName,
            cancellationToken);

        return response;
    }
}