using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Pagination;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.GetPatientEncounters;

/// <summary>
///     Maps the endpoint: returns a page of the patient's encounters, newest first.
/// </summary>
public sealed class GetPatientEncountersEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.GetPatientEncounters, GetPatientEncountersHandler.Handle)
            .WithName(EndpointName.GetPatientEncounters)
            .WithTags(EndpointTag.Encounters)
            .Produces<PagedResponse<EncounterResponse>>()
            .RequireAuthorization();
    }
}