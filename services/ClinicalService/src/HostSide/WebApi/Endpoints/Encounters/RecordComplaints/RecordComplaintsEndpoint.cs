using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Responses;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.Encounters.RecordComplaints;

/// <summary>
///     Maps the endpoint: records the patient's complaints.
/// </summary>
public sealed class RecordComplaintsEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(Routes.RecordComplaints, RecordComplaintsHandler.Handle)
            .WithName(EndpointName.RecordComplaints)
            .WithTags(EndpointTag.Encounters)
            .Produces<EncounterResponse>()
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}