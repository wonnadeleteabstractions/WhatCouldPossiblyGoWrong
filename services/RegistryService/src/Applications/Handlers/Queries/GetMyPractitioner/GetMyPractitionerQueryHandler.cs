using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetMyPractitioner;

/// <summary>
///     Handles <see cref="GetMyPractitionerQuery"/>.
/// </summary>
public sealed class GetMyPractitionerQueryHandler(
    IPractitionerService practitionerService) : IQueryHandler<GetMyPractitionerQuery, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        GetMyPractitionerQuery request,
        CancellationToken cancellationToken)
    {
        return await practitionerService.GetByUserIdAsync(
            request.UserId,
            cancellationToken);
    }
}