using System.Runtime.CompilerServices;
using System.Text;

namespace Xcsb.Models;

public readonly ref struct StringView
{
    private readonly ReadOnlySpan<byte> _data;
    private readonly ushort _count;

    public StringView(ReadOnlySpan<byte> data, ushort count)
    {
        _data = data;
        _count = count;
    }

    public int Length => _count;

    public ReadOnlySpan<byte> this[int index]
    {
        get
        {
            if (index < 0) throw new IndexOutOfRangeException();

            ReadOnlySpan<byte> data = _data;
            int offset = 0;

            for (int i = 0;; i++)
            {
                int length = data[offset++];

                if (length > data.Length - offset) throw new FormatException("Invalid string length.");

                if (i == index)
                    return data.Slice(offset, length);

                offset += length;
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Enumerator GetEnumerator() => new(_data);

    public ref struct Enumerator
    {
        private ReadOnlySpan<byte> _remaining;

        public ReadOnlySpan<byte> Current { get; private set; }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Enumerator(ReadOnlySpan<byte> data)
        {
            _remaining = data;
            Current = default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool MoveNext()
        {
            ReadOnlySpan<byte> remaining = _remaining;

            if (remaining.IsEmpty)
                return false;

            int length = remaining[0];

            if (length >= remaining.Length) // needs 1 + length bytes
                throw new FormatException("Invalid string length.");

            if (length == 0 && IsAllZero(remaining))
                return false;

            Current = remaining.Slice(1, length);
            _remaining = remaining.Slice(length + 1);
            return true;
        }

        private static bool IsAllZero(ReadOnlySpan<byte> data)
        {
#if NET7_0_OR_GREATER
            return data.IndexOfAnyExcept((byte)0) < 0;
#else
            return data.IsEmpty || (data.Slice(1).SequenceEqual(data.Slice(0, data.Length - 1)));
#endif
        }
    }

    public static explicit operator string[](StringView value) =>
        value.ToArray();

    public string[] ToArray()
    {
        var result = new string[_count];
        for (var i = 0; i < _count; i++)
        {
            result[i] = Encoding.UTF8.GetString(this[i]);
        }

        return result;
    }
}