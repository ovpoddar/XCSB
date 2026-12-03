using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public readonly struct GetMotionEventsReply : IXReply<GetMotionEventsReply, GetMotionEventsResponse>
{
    private readonly byte[] _data;

    private GetMotionEventsReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for GetMotionEventsReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
    private uint EventsLen => Unsafe.As<byte, uint>(ref _data[8]);
    public ReadOnlySpan<TimeCoord> Events => MemoryMarshal.Cast<byte, TimeCoord>(new ReadOnlySpan<byte>(_data, 32, ((int)EventsLen) * 8));



    public GetMotionEventsReply FromBytes(byte[] response) => new GetMotionEventsReply(response);
}