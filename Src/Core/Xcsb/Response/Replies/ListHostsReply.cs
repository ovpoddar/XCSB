using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public readonly struct ListHostsReply : IXReply<ListHostsReply, ListHostsResponse>
{
    private readonly byte[] _data;

    private ListHostsReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ListHostsReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
    public AccessControlMode Mode => (AccessControlMode)_data[1];
    private ushort HostsLen => Unsafe.As<byte, ushort>(ref _data[8]);
    public readonly ReadOnlySpan<uint> Hosts => MemoryMarshal.Cast<byte, uint>(new ReadOnlySpan<byte>(_data, 32, (int)Length * 4));

    public ListHostsReply FromBytes(byte[] response) => new ListHostsReply(response);
}
