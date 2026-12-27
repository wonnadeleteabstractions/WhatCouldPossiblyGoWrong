using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Validators;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetFacilities;

/// <summary>
///     Validates <see cref="GetFacilitiesQuery"/>.
/// </summary>
public sealed class GetFacilitiesQueryValidator : AbstractValidator<GetFacilitiesQuery>
{
    public GetFacilitiesQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, RegistryLimits.MaxPageSize);
    }
}