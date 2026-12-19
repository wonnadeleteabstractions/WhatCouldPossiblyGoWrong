using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.CancelReferral;

/// <summary>
///     Handles <see cref="CancelReferralCommand"/> and publishes <see cref="ReferralCancelledEvent"/>.
/// </summary>
public sealed class CancelReferralCommandHandler(
    IReferralService referralService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<CancelReferralCommand, ReferralResponse>
{
    /// <inheritdoc />
    public async Task<ReferralResponse> Handle(
        CancelReferralCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await referralService.CancelAsync(
            request.ReferralId,
            request.DoctorId,
            now,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new ReferralCancelledEvent(
                response.PatientId,
                response.Id,
                response.Speciality,
                now),
            cancellationToken);

        return response;
    }
}