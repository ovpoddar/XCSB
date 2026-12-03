using System.Runtime.CompilerServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public readonly struct GetImageReply : IXReply<GetImageReply, GetImageResponse>
{
    private readonly byte[] _data;

    private GetImageReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for GetImageReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public byte Depth => _data[1];
    public uint Visual => Unsafe.As<byte, uint>(ref _data[8]);
    public ReadOnlySpan<byte> Data => new ReadOnlySpan<byte>(_data, 32, ((int)Length * 4));

    public GetImageReply FromBytes(byte[] response) => new GetImageReply(response);
}