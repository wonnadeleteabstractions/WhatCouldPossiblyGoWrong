using WhatCouldPossiblyGoWrong.ClinicalService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Events;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;
using WhatCouldPossiblyGoWrong.Shared.RabbitMq.Abstractions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Applications.Handlers.Commands.IssueReferral;

/// <summary>
///     Handles <see cref="IssueReferralCommand"/> and publishes <see cref="ReferralIssuedEvent"/>.
/// </summary>
public sealed class IssueReferralCommandHandler(
    IReferralService referralService,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : ICommandHandler<IssueReferralCommand, ReferralResponse>
{
    /// <inheritdoc />
    public async Task<ReferralResponse> Handle(
        IssueReferralCommand request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();

        var response = await referralService.IssueAsync(
            request.PatientId,
            request.DoctorId,
            request.Speciality,
            request.Reason,
            request.ValidUntil,
            now,
            cancellationToken);

        await eventPublisher.PublishAsync(
            new ReferralIssuedEvent(
                response.PatientId,
                response.Id,
                response.Speciality,
                response.ValidUntil,
                response.IssuedAt),
            cancellationToken);

        return response;
    }
}