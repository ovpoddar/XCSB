using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public readonly struct ListFontsReply : IXReply<ListFontsReply, ListFontsResponse>
{
    private readonly byte[] _data;

    private ListFontsReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ListFontsReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
    private ushort NamesLen => Unsafe.As<byte, ushort>(ref _data[8]);
    public StringView Fonts => new StringView(_data.AsSpan(32), this.NamesLen);

    public ListFontsReply FromBytes(byte[] response) => new ListFontsReply(response);
}