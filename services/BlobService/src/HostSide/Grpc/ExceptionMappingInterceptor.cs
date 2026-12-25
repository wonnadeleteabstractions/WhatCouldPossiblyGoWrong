using System.Data.Common;
using System.Net.Sockets;
using FluentValidation;
using Grpc.Core;
using Grpc.Core.Interceptors;
using Microsoft.EntityFrameworkCore.Storage;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;

namespace WhatCouldPossiblyGoWrong.BlobService.HostSide.Grpc;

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
        catch (Exception exception) when (exception is not RpcException and not OperationCanceledException)
        {
            throw Map(exception, context);
        }
    }

    /// <inheritdoc />
    public override async Task<TResponse> ClientStreamingServerHandler<TRequest, TResponse>(
        IAsyncStreamReader<TRequest> requestStream,
        ServerCallContext context,
        ClientStreamingServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(requestStream, context);
        }
        catch (Exception exception) when (exception is not RpcException and not OperationCanceledException)
        {
            throw Map(exception, context);
        }
    }

    private RpcException Map(Exception exception, ServerCallContext context)
    {
        switch (exception)
        {
            case ValidationException validation:
                var message = string.Join("; ", validation.Errors.Select(error => error.ErrorMessage));
                return new RpcException(new Status(StatusCode.InvalidArgument, message));

            case BadRequestException or DomainException:
                return new RpcException(new Status(StatusCode.InvalidArgument, exception.Message));

            case NotFoundException:
                return new RpcException(new Status(StatusCode.NotFound, exception.Message));

            case ConflictException:
                return new RpcException(new Status(StatusCode.FailedPrecondition, exception.Message));

            case not null when IsTransient(exception):
                logger.LogWarning(exception, "Transient storage error in gRPC call {Method}", context.Method);
                return new RpcException(new Status(StatusCode.Unavailable, "The file storage is temporarily unavailable."));

            default:
                logger.LogError(exception, "Unhandled error in gRPC call {Method}", context.Method);
                return new RpcException(new Status(StatusCode.Internal, "Internal error."));
        }
    }

    /// <summary>
    ///     Outages of MinIO or Postgres: the client may retry, so they map to Unavailable instead of Internal.
    /// </summary>
    private static bool IsTransient(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is HttpRequestException
                or SocketException
                or TimeoutException
                or IOException
                or RetryLimitExceededException
                or DbException { IsTransient: true }
                or Minio.Exceptions.ConnectionException)
            {
                return true;
            }
        }

        return false;
    }
}