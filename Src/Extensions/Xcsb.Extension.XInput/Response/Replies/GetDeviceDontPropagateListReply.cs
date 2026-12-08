using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Extension.XInput.Models;

namespace Xcsb.Extension.XInput.Response.Replies;
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct GetDeviceDontPropagateListReply : IXReply<GetDeviceDontPropagateListReply, GetDeviceDontPropagateListResponse>
{
    private readonly byte[] _data;

    private GetDeviceDontPropagateListReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for GetDeviceDontPropagateListReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public byte XiReplyType => _data[1];
    public ushort NumClasses => Unsafe.As<byte, ushort>(ref _data[8]);
    public ReadOnlySpan<uint> Classes => MemoryMarshal.Cast<byte, uint>(new ReadOnlySpan<byte>(_data, 32, ((int)NumClasses) * 4));

    public GetDeviceDontPropagateListReply FromBytes(byte[] response) => new GetDeviceDontPropagateListReply(response);
}