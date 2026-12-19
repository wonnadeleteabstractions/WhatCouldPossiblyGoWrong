using WhatCouldPossiblyGoWrong.ClinicalService.Contracts.Constants;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.HostSide.Endpoints;

namespace WhatCouldPossiblyGoWrong.ClinicalService.HostSide.WebApi.Endpoints.MedicalCards.SetBloodType;

/// <summary>
///     Maps the endpoint: records the patient's blood type.
/// </summary>
public sealed class SetBloodTypeEndpoint : IEndpoint
{
    /// <inheritdoc />
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(Routes.SetBloodType, SetBloodTypeHandler.Handle)
            .WithName(EndpointName.SetBloodType)
            .WithTags(EndpointTag.MedicalCards)
            .RequireAuthorization(policy => policy.RequireRole(
                nameof(UserRole.Doctor)));
    }
}