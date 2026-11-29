using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct ColorMapNotifyEvent : IXEvent<ColorMapNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Window;
    public uint ColorMap;
    public byte New;
    public ColormapState State;


    public ref readonly ColorMapNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<ColorMapNotifyEvent>();
        if (result.ResponseHeader.Reply != ResponseType.ColormapNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public ColorMapNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<ColorMapNotifyEvent>();
    }
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct ColormapNotifyEvent : IXEvent<ColormapNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 32;

    private ColormapNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ColormapNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Colormap => Unsafe.As<byte, uint>(ref _data[8]);
    public bool New => _data[12] != 0;
    public byte State => _data[13];

    public ColormapNotifyEvent FromBytes(byte[] response) => new ColormapNotifyEvent(response);
}