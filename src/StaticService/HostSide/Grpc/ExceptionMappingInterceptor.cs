using FluentValidation;
using Grpc.Core;
using Grpc.Core.Interceptors;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;

namespace WhatCouldPossiblyGoWrong.StaticService.HostSide.Grpc;

/// <summary>
///     Maps application exceptions to gRPC status codes.
/// </summary>
public sealed class ExceptionMappingInterceptor(
    ILogger<ExceptionMappingInterceptor> logger) : Interceptor
{
    /// <inheritdoc />
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(request, context);
        }
        catch (ValidationException exception)
        {
            var message = string.Join("; ", exception.Errors.Select(error => error.ErrorMessage));
            throw new RpcException(new Status(StatusCode.InvalidArgument, message));
        }
        catch (NotFoundException exception)
        {
            throw new RpcException(new Status(StatusCode.NotFound, exception.Message));
        }
        catch (Exception exception) when (exception is not RpcException and not OperationCanceledException)
        {
            logger.LogError(exception, "Unhandled error in gRPC call {Method}", context.Method);
            throw new RpcException(new Status(StatusCode.Internal, "Internal error."));
        }
    }
}