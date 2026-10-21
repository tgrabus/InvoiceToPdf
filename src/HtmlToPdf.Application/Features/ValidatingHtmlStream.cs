namespace HtmlToPdf.Application.Features;

internal sealed class ValidatingHtmlStream(Stream source, int maximumSizeBytes) : Stream
{
    private long _bytesRead;
    private bool _endValidated;

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(offset + count, buffer.Length);
        return Read(buffer.AsSpan(offset, count));
    }

    public override int Read(Span<byte> buffer)
    {
        if (buffer.IsEmpty || _endValidated)
        {
            return 0;
        }

        var allowedBytes = GetReadLimit(buffer.Length);
        var bytesRead = source.Read(buffer[..allowedBytes]);
        return ValidateRead(buffer[..bytesRead], bytesRead);
    }

    public override ValueTask<int> ReadAsync(
        Memory<byte> buffer,
        CancellationToken cancellationToken = default)
    {
        if (buffer.IsEmpty || _endValidated)
        {
            return ValueTask.FromResult(0);
        }

        var allowedBytes = GetReadLimit(buffer.Length);
        return ReadAndValidateAsync(buffer[..allowedBytes], cancellationToken);
    }

    public override Task<int> ReadAsync(
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(offset + count, buffer.Length);
        return ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();
    }

    public override void Flush()
    {
    }

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
    }

    private int GetReadLimit(int requestedBytes) =>
        (int)Math.Min(requestedBytes, maximumSizeBytes - _bytesRead + 1);

    private async ValueTask<int> ReadAndValidateAsync(
        Memory<byte> buffer,
        CancellationToken cancellationToken)
    {
        var bytesRead = await source.ReadAsync(buffer, cancellationToken);
        return ValidateRead(buffer.Span[..bytesRead], bytesRead);
    }

    private int ValidateRead(ReadOnlySpan<byte> buffer, int bytesRead)
    {
        if (bytesRead == 0)
        {
            _endValidated = true;
            if (_bytesRead == 0)
            {
                throw new EmptyHtmlDocumentException();
            }
        }

        _bytesRead += bytesRead;
        if (_bytesRead > maximumSizeBytes)
        {
            throw new HtmlDocumentTooLargeException();
        }

        return bytesRead;
    }
}

internal sealed class EmptyHtmlDocumentException : Exception;

internal sealed class HtmlDocumentTooLargeException : Exception;
