using Grpc.Core;
using WhatCouldPossiblyGoWrong.BlobService.Contracts.Grpc;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;

namespace WhatCouldPossiblyGoWrong.BlobService.HostSide.Grpc;

/// <summary>
///     Read-only stream over the content chunks of an <c>UploadFile</c> call.
/// </summary>
public sealed class UploadChunkStream(
    IAsyncStreamReader<UploadFileRequest> requestStream,
    long declaredSize) : Stream
{
    private ReadOnlyMemory<byte> _current = ReadOnlyMemory<byte>.Empty;
    private long _received;
    private bool _completed;

    /// <inheritdoc />
    public override bool CanRead => true;

    /// <inheritdoc />
    public override bool CanSeek => false;

    /// <inheritdoc />
    public override bool CanWrite => false;

    /// <inheritdoc />
    public override long Length => declaredSize;

    /// <inheritdoc />
    public override long Position
    {
        get => _received - _current.Length;
        set => throw new NotSupportedException();
    }

    /// <inheritdoc />
    public override async ValueTask<int> ReadAsync(
        Memory<byte> buffer,
        CancellationToken cancellationToken = default)
    {
        while (_current.IsEmpty)
        {
            if (_completed || !await requestStream.MoveNext(cancellationToken))
            {
                _completed = true;

                return _received == declaredSize
                    ? 0
                    : throw new BadRequestException(
                        $"The upload ended after {_received} bytes, but {declaredSize} bytes were declared.");
            }

            var message = requestStream.Current;

            if (message.PayloadCase is not UploadFileRequest.PayloadOneofCase.Chunk)
            {
                throw new BadRequestException("Only the first message of an upload may carry metadata.");
            }

            _received += message.Chunk.Length;

            if (_received > declaredSize)
            {
                throw new BadRequestException(
                    $"The upload is longer than the {declaredSize} bytes that were declared.");
            }

            _current = message.Chunk.Memory;
        }

        var count = Math.Min(buffer.Length, _current.Length);
        _current[..count].CopyTo(buffer);
        _current = _current[count..];

        return count;
    }

    /// <inheritdoc />
    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
        ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

    /// <inheritdoc />
    public override int Read(byte[] buffer, int offset, int count) =>
        ReadAsync(buffer.AsMemory(offset, count)).AsTask().GetAwaiter().GetResult();

    /// <inheritdoc />
    public override void Flush()
    {
    }

    /// <inheritdoc />
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    /// <inheritdoc />
    public override void SetLength(long value) => throw new NotSupportedException();

    /// <inheritdoc />
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}