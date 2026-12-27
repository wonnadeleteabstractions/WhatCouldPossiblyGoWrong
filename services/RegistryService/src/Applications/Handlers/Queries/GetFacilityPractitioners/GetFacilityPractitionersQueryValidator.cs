using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Validators;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetFacilityPractitioners;

/// <summary>
///     Validates <see cref="GetFacilityPractitionersQuery"/>.
/// </summary>
public sealed class GetFacilityPractitionersQueryValidator : AbstractValidator<GetFacilityPractitionersQuery>
{
    public GetFacilityPractitionersQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, RegistryLimits.MaxPageSize);
    }
}