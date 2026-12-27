using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Commands.AddSpeciality;

/// <summary>
///     Handles <see cref="AddSpecialityCommand"/>.
/// </summary>
public sealed class AddSpecialityCommandHandler(
    IPractitionerService practitionerService) : ICommandHandler<AddSpecialityCommand, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        AddSpecialityCommand request,
        CancellationToken cancellationToken)
    {
        var response = await practitionerService.AddSpecialityAsync(
            request.PractitionerId,
            request.Speciality,
            cancellationToken);

        return response;
    }
}