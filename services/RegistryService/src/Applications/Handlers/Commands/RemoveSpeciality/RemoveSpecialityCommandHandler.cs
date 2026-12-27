using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.RemoveSpeciality;

/// <summary>
///     Handles <see cref="RemoveSpecialityCommand"/>.
/// </summary>
public sealed class RemoveSpecialityCommandHandler(
    IPractitionerService practitionerService) : ICommandHandler<RemoveSpecialityCommand, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        RemoveSpecialityCommand request,
        CancellationToken cancellationToken)
    {
        var response = await practitionerService.RemoveSpecialityAsync(
            request.PractitionerId,
            request.Speciality,
            cancellationToken);

        return response;
    }
}