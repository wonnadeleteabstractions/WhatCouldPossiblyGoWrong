namespace WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Queries;

/// <summary>
///     Pagination parameters for queries that support paging.
/// </summary>
/// <typeparam name="TResponse">Response type.</typeparam>
public record PagedQuery<TResponse>(
    int PageNumber,
    int PageSize) : IQuery<TResponse>, IPagedQuery;