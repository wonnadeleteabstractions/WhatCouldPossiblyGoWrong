namespace WhatCouldPossiblyGoWrong.Shared.Common.Pagination;

/// <summary>
///     A page of items with the information needed to request the next pages.
/// </summary>
public sealed record PagedResponse<TItem>(
    IReadOnlyList<TItem> Items,
    int PageNumber,
    int PageSize,
    int TotalCount)
{
    /// <summary>
    ///     Total number of pages.
    /// </summary>
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    /// <summary>
    ///     Whether there is a next page of items after the current page.
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>
    ///     Whether there is a previous page of items before the current page.
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>
    ///     Number of items to skip to read the given page.
    /// </summary>
    public static int Offset(int pageNumber, int pageSize) =>
       (int)Math.Min((Math.Max(pageNumber, 1) - 1L) * Math.Max(pageSize, 0), int.MaxValue);
}