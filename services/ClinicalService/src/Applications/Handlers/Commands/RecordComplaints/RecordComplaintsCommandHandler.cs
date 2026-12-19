using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.RecordComplaints;

/// <summary>
///     Handles <see cref="RecordComplaintsCommand"/>.
/// </summary>
public sealed class RecordComplaintsCommandHandler(
    IEncounterService encounterService) : ICommandHandler<RecordComplaintsCommand, EncounterResponse>
{
    /// <inheritdoc />
    public async Task<EncounterResponse> Handle(
        RecordComplaintsCommand request,
        CancellationToken cancellationToken)
    {
        return await encounterService.RecordComplaintsAsync(
            request.EncounterId,
            request.DoctorId,
            request.Value,
            cancellationToken);
    }
}