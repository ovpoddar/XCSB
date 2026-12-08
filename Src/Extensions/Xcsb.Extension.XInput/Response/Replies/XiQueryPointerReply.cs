using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Extension.XInput.Models;

namespace Xcsb.Extension.XInput.Response.Replies;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct XiQueryPointerReply : IXReply<XiQueryPointerReply, XiQueryPointerResponse>
{
    private readonly byte[] _data;

    private XiQueryPointerReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 56)
            throw new ArgumentException("Buffer too small for XiQueryPointerReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public uint Root => Unsafe.As<byte, uint>(ref _data[8]);
    public uint Child => Unsafe.As<byte, uint>(ref _data[12]);
    public int RootX => Unsafe.As<byte, int>(ref _data[16]);
    public int RootY => Unsafe.As<byte, int>(ref _data[20]);
    public int WinX => Unsafe.As<byte, int>(ref _data[24]);
    public int WinY => Unsafe.As<byte, int>(ref _data[28]);
    public bool SameScreen => _data[32] != 0;
    private ushort ButtonsLen => Unsafe.As<byte, ushort>(ref _data[34]);
    public ModifierInfo Mods => Unsafe.As<byte, ModifierInfo>(ref _data[36]);
    public GroupInfo Group => Unsafe.As<byte, GroupInfo>(ref _data[52]);
    public ReadOnlySpan<uint> Buttons => MemoryMarshal.Cast<byte, uint>(new ReadOnlySpan<byte>(_data, 56, ButtonsLen * 4));

    public XiQueryPointerReply FromBytes(byte[] response) => new XiQueryPointerReply(response);
}