using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct GraphicsExposeEvent : IXEvent<GraphicsExposeEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Drawable;
    public ushort X;
    public ushort Y;
    public ushort Width;
    public ushort Height;
    public ushort MinorOpcode;
    public ushort Count;
    public byte MajorOpcode;

    public ref readonly GraphicsExposeEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<GraphicsExposeEvent>();
            if (result.ResponseHeader.Reply != ResponseType.GraphicsExpose || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public GraphicsExposeEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<GraphicsExposeEvent>();
    }
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct GraphicsExposureEvent : IXEvent<GraphicsExposureEvent>
{
    private readonly byte[] _data;
    public const byte Number = 13;

    private GraphicsExposureEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for GraphicsExposureEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Drawable => Unsafe.As<byte, uint>(ref _data[4]);
    public ushort X => Unsafe.As<byte, ushort>(ref _data[8]);
    public ushort Y => Unsafe.As<byte, ushort>(ref _data[10]);
    public ushort Width => Unsafe.As<byte, ushort>(ref _data[12]);
    public ushort Height => Unsafe.As<byte, ushort>(ref _data[14]);
    public ushort MinorOpcode => Unsafe.As<byte, ushort>(ref _data[16]);
    public ushort Count => Unsafe.As<byte, ushort>(ref _data[18]);
    public byte MajorOpcode => _data[20];

    public GraphicsExposureEvent FromBytes(byte[] response) => new GraphicsExposureEvent(response);
}

