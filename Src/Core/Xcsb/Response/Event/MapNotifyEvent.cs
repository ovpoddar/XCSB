using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct MapNotifyEvent : IXEvent<MapNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Event;
    public uint Window;
    public bool OverrideRedirect;

    public ref readonly MapNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<MapNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.MapNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public MapNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<MapNotifyEvent>();
    }
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct MapNotifyEvent : IXEvent<MapNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 19;

    private MapNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for MapNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Event => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[8]);
    public bool OverrideRedirect => _data[12] != 0;

    public MapNotifyEvent FromBytes(byte[] response) => new MapNotifyEvent(response);
}