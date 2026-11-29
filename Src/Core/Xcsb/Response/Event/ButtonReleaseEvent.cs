using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Masks;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct ButtonReleaseEvent : IXEvent<ButtonReleaseEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint TimeStamp;
    public uint RootWindow;
    public uint EventWindow;
    public uint ChildWindow;
    public short RootX;
    public short RootY;
    public short EventX;
    public short EventY;
    public KeyButMask State;
    private sbyte _isSameScreen;
    public bool IsSameScreen => _isSameScreen == 1;

    public ref readonly ButtonReleaseEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<ButtonReleaseEvent>();
        if (result.ResponseHeader.Reply != ResponseType.ButtonRelease || response.Length != 32) 
            throw new Exception("Invalid response");
        return ref result;
    }

    public ButtonReleaseEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<ButtonReleaseEvent>();
    }
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct ButtonReleaseEvent : IXEvent<ButtonReleaseEvent>
{
    private readonly byte[] _data;
    public const byte Number = 5;

    private ButtonReleaseEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ButtonReleaseEvent.", nameof(data));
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

    public ButtonReleaseEvent FromBytes(byte[] response) => new ButtonReleaseEvent(response);
}
