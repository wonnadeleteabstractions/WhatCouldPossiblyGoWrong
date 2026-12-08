using FluentValidation;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

namespace WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Validators;

/// <summary>
///     Base validator of paged queries.
/// </summary>
public abstract class PagedQueryValidator<TQuery> : AbstractValidator<TQuery>
    where TQuery : IPagedQuery
{
    /// <summary>
    ///     Lower bound (exclusive) of page numbers and sizes.
    /// </summary>
    public const int MinValue = 0;

    /// <summary>
    ///     Largest page size.
    /// </summary>
    public const int MaxPageSize = 100;

    /// <summary>
    ///     Largest page number; deeper pages are not useful and would only make the database skip rows.
    /// </summary>
    public const int MaxPageNumber = 100_000;

    protected PagedQueryValidator()
    {
        RuleFor(q => q.PageNumber)
            .GreaterThan(MinValue).WithMessage($"Page number must be greater than {MinValue}.")
            .LessThanOrEqualTo(MaxPageNumber).WithMessage($"Page number must not exceed {MaxPageNumber}.");

        RuleFor(q => q.PageSize)
            .GreaterThan(MinValue).WithMessage($"Page size must be greater than {MinValue}.")
            .LessThanOrEqualTo(MaxPageSize).WithMessage($"Page size must not exceed {MaxPageSize} items.");
    }
}
