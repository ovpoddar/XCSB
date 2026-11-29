using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct MotionNotifyEvent : IXEvent<MotionNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, Motion> ResponseHeader;
    public uint Time;
    public uint Root;
    public uint Window;
    public uint Child;
    public short RootX;
    public short RootY;
    public short EventX;
    public short EventY;
    public ushort State;
    private sbyte _sameScreen;

    public bool IsSameScreen => _sameScreen == 1;

    public ref readonly MotionNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<MotionNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.MotionNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public MotionNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<MotionNotifyEvent>();
    }
}
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct MotionNotifyEvent : IXEvent<MotionNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 6;

    private MotionNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for MotionNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public byte Detail => _data[1];
    public uint Time => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Root => Unsafe.As<byte, uint>(ref _data[8]);
    public uint Event => Unsafe.As<byte, uint>(ref _data[12]);
    public uint Child => Unsafe.As<byte, uint>(ref _data[16]);
    public short RootX => Unsafe.As<byte, short>(ref _data[20]);
    public short RootY => Unsafe.As<byte, short>(ref _data[22]);
    public short EventX => Unsafe.As<byte, short>(ref _data[24]);
    public short EventY => Unsafe.As<byte, short>(ref _data[26]);
    public ushort State => Unsafe.As<byte, ushort>(ref _data[28]);
    public bool SameScreen => _data[30] != 0;

    public MotionNotifyEvent FromBytes(byte[] response) => new MotionNotifyEvent(response);
}

