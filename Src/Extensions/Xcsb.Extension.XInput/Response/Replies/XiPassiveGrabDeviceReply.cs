using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Extension.XInput.Models;
using Xcsb.Models;

namespace Xcsb.Extension.XInput.Response.Replies;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct XiPassiveGrabDeviceReply : IXReply<XiPassiveGrabDeviceReply, XiPassiveGrabDeviceResponse>
{
    private readonly byte[] _data;

    private XiPassiveGrabDeviceReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for XiPassiveGrabDeviceReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public ushort NumModifiers => Unsafe.As<byte, ushort>(ref _data[8]);

    public ReadOnlySpan<GrabModifierInfo> Modifier =>
        MemoryMarshal.Cast<byte, GrabModifierInfo>(new ReadOnlySpan<byte>(_data, 32, NumModifiers * 8));

    public XiPassiveGrabDeviceReply FromBytes(byte[] response) => new XiPassiveGrabDeviceReply(response);
}