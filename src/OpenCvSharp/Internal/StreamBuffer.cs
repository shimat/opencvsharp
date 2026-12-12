namespace OpenCvSharp.Internal;

internal static class StreamBuffer
{
    internal static ReadOnlySpan<byte> ReadRemaining(Stream stream)
    {
        if (!stream.CanRead)
            throw new ArgumentException("Unreadable stream", nameof(stream));

        // Subclasses may transform the bytes in CopyTo. Only borrow a plain MemoryStream.
        if (stream.GetType() == typeof(MemoryStream) &&
            ((MemoryStream)stream).TryGetBuffer(out var buffer))
        {
            if (stream.Position >= buffer.Count)
                return [];

            var remaining = buffer.AsSpan((int)stream.Position);
            stream.Position = buffer.Count;
            return remaining;
        }

        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.GetBuffer().AsSpan(0, (int)copy.Length);
    }
}
