using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Connection.Response.Replies.Internals;
using Xcsb.Models;

namespace Xcsb.Connection.Response.Replies;

public readonly struct ListExtensionsReply : IXReply<ListExtensionsReply, ListExtensionsResponse>
{
    private readonly byte[] _data;

    private ListExtensionsReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ListExtensionsReply.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    private byte NamesLen => _data[1];
    public StringView Names => new StringView(_data.AsSpan(32), this.NamesLen);

    public ListExtensionsReply FromBytes(byte[] response) => new ListExtensionsReply(response);
}