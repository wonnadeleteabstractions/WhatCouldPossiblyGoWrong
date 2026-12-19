using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.StartEncounter;

/// <summary>
///     Handles <see cref="StartEncounterCommand"/>.
/// </summary>
public sealed class StartEncounterCommandHandler(
    IEncounterService encounterService,
    TimeProvider timeProvider) : ICommandHandler<StartEncounterCommand, EncounterResponse>
{
    /// <inheritdoc />
    public async Task<EncounterResponse> Handle(
        StartEncounterCommand request,
        CancellationToken cancellationToken)
    {
        return await encounterService.CreateAsync(
            request.PatientId,
            request.DoctorId,
            request.FacilityId,
            request.ReferralId,
            timeProvider.GetUtcNow(),
            cancellationToken);
    }
}