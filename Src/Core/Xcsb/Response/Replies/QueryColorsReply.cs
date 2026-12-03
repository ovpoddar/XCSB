using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public readonly struct QueryColorsReply : IXReply<QueryColorsReply, QueryColorsResponse>
{
    private readonly byte[] _data;

    private QueryColorsReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for QueryColorsReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
    private ushort ColorsLen => Unsafe.As<byte, ushort>(ref _data[8]);
    public readonly ReadOnlySpan<Pixel> Colors => MemoryMarshal.Cast<byte, Pixel>(new ReadOnlySpan<byte>(_data, 32, ColorsLen * 8));

    public QueryColorsReply FromBytes(byte[] response) => new QueryColorsReply(response);
}
