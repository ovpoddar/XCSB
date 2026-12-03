using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public struct QueryFontReply : IXReply<QueryFontReply, QueryFontResponse>
{
    private readonly byte[] _data;

    private QueryFontReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 60)
            throw new ArgumentException("Buffer too small for QueryFontReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
    public CharInfo MinBounds => Unsafe.As<byte, CharInfo>(ref _data[8]);
    public CharInfo MaxBounds => Unsafe.As<byte, CharInfo>(ref _data[24]);
    public ushort MinCharOrByte2 => Unsafe.As<byte, ushort>(ref _data[40]);
    public ushort MaxCharOrByte2 => Unsafe.As<byte, ushort>(ref _data[42]);
    public ushort DefaultChar => Unsafe.As<byte, ushort>(ref _data[44]);
    private ushort PropertiesLen => Unsafe.As<byte, ushort>(ref _data[46]);
    public FontDraw DrawDirection => (FontDraw)_data[48];
    public byte MinByte1 => _data[49];
    public byte MaxByte1 => _data[50];
    public bool AllCharsExist => _data[51] != 0;
    public short FontAscent => Unsafe.As<byte, short>(ref _data[52]);
    public short FontDescent => Unsafe.As<byte, short>(ref _data[54]);

    private uint CharInfosLen => Unsafe.As<byte, uint>(ref _data[56]);
    public ReadOnlySpan<FontProp> Properties =>
        MemoryMarshal.Cast<byte, FontProp>(new ReadOnlySpan<byte>(_data, 60, PropertiesLen * 8));

    public ReadOnlySpan<CharInfo> CharInfo =>
        MemoryMarshal.Cast<byte, CharInfo>(new ReadOnlySpan<byte>(_data, 60 + (PropertiesLen * 8),
            (int)CharInfosLen * 12));
    public QueryFontReply FromBytes(byte[] response) => new QueryFontReply(response);
}
