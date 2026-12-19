using MediatR;

namespace WhatCouldPossiblyGoWrong.Shared.Cqs.Abstractions.Handlers;

/// <summary>
///     Authorization handler that validates access before message processing.
/// </summary>
/// <typeparam name="TRequest">Type of request.</typeparam>
public interface IAuthorizationHandler<in TRequest>
    where TRequest : IBaseRequest
{
    /// <summary>
    ///     Determines whether the current user is authorized to process the request.
    /// </summary>
    Task AuthorizeAsync(
        TRequest request,
        CancellationToken cancellationToken);
}