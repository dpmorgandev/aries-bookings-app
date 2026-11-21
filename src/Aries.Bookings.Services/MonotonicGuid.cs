using System.Security.Cryptography;

namespace Aries.Bookings.Services;

/// <summary>
/// A version 7 id (RFC 9562, method 1) that always rises: ids made at the same millisecond count up in the 12 bits after
/// the version, so rows ordered by (<c>created_at</c>, <c>id</c>) read in the order they were made. <c>Guid.CreateVersion7</c>
/// fills those bits at random, so two ids of one millisecond would sort either way.
/// </summary>
internal static class MonotonicGuid
{
    private const int SequenceLimit = 1 << 12;

    private static readonly Lock Gate = new();
    private static long lastMilliseconds;
    private static int sequence;

    public static Guid Create(DateTimeOffset now)
    {
        long milliseconds;
        int next;
        lock (Gate)
        {
            (lastMilliseconds, sequence) = Advance(now.ToUnixTimeMilliseconds());
            (milliseconds, next) = (lastMilliseconds, sequence);
        }

        Span<byte> bytes = stackalloc byte[16];
        RandomNumberGenerator.Fill(bytes);
        for (var index = 0; index < 6; index++)
        {
            bytes[index] = (byte)(milliseconds >> (8 * (5 - index)));
        }

        bytes[6] = (byte)(0x70 | (next >> 8));
        bytes[7] = (byte)(next & 0xFF);
        bytes[8] = (byte)((bytes[8] & 0x3F) | 0x80);
        return new Guid(bytes, bigEndian: true);
    }

    /// <summary>A later millisecond restarts the count; the same or an earlier one carries on from the last, and a full count moves to the next millisecond.</summary>
    private static (long Milliseconds, int Sequence) Advance(long milliseconds)
    {
        if (milliseconds > lastMilliseconds)
        {
            return (milliseconds, 0);
        }

        return sequence + 1 < SequenceLimit ? (lastMilliseconds, sequence + 1) : (lastMilliseconds + 1, 0);
    }
}
