using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct LeaveNotifyEvent : IXEvent<LeaveNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 8;

    private LeaveNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for LeaveNotifyEvent.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public NotifyDetail Detail => (NotifyDetail)_data[1];
    public uint Time => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Root => Unsafe.As<byte, uint>(ref _data[8]);
    public uint Event => Unsafe.As<byte, uint>(ref _data[12]);
    public uint Child => Unsafe.As<byte, uint>(ref _data[16]);
    public short RootX => Unsafe.As<byte, short>(ref _data[20]);
    public short RootY => Unsafe.As<byte, short>(ref _data[22]);
    public short EventX => Unsafe.As<byte, short>(ref _data[24]);
    public short EventY => Unsafe.As<byte, short>(ref _data[26]);
    public ushort State => Unsafe.As<byte, ushort>(ref _data[28]);
    public NotifyMode Mode => (NotifyMode)_data[30];
    public byte SameScreenFocus => _data[31];

    public LeaveNotifyEvent FromBytes(byte[] response) => new LeaveNotifyEvent(response);
}