using WhatCouldPossiblyGoWrong.RegistryService.Applications.Services.Abstractions;
using WhatCouldPossiblyGoWrong.RegistryService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetPractitioner;

/// <summary>
///     Handles <see cref="GetPractitionerQuery"/>.
/// </summary>
public sealed class GetPractitionerQueryHandler(
    IPractitionerService practitionerService) : IQueryHandler<GetPractitionerQuery, PractitionerResponse>
{
    /// <inheritdoc />
    public async Task<PractitionerResponse> Handle(
        GetPractitionerQuery request,
        CancellationToken cancellationToken)
    {
        return await practitionerService.GetAsync(
            request.PractitionerId,
            cancellationToken);
    }
}