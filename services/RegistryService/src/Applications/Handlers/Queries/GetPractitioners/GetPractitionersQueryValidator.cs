using FluentValidation;
using WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Validators;

namespace WhatCouldPossiblyGoWrong.RegistryService.Applications.Handlers.Queries.GetPractitioners;

/// <summary>
///     Validates <see cref="GetPractitionersQuery"/>.
/// </summary>
public sealed class GetPractitionersQueryValidator : AbstractValidator<GetPractitionersQuery>
{
    public GetPractitionersQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, RegistryLimits.MaxPageSize);
    }
}