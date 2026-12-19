using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.GetDoctorEncounters;

/// <summary>
///     Maps the endpoint: returns a page of encounters conducted by the current doctor, newest first.
/// </summary>
public sealed class GetDoctorEncountersEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetDoctorEncounters, GetDoctorEncountersHandler.Handle)
            .WithName(EndpointName.GetDoctorEncounters)
            .WithTags(EndpointTag.Encounters)
            .Produces<PagedResponse<EncounterResponse>>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}