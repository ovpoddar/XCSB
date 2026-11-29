using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct MapRequestEvent : IXEvent<MapRequestEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Parent;
    public uint Window;

    public ref readonly MapRequestEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<MapRequestEvent>();
            if (result.ResponseHeader.Reply != ResponseType.MapRequest || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public MapRequestEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<MapRequestEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct MapRequestEvent : IXEvent<MapRequestEvent>
{
    private readonly byte[] _data;
    public const byte Number = 20;

    private MapRequestEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for MapRequestEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Parent => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[8]);

    public MapRequestEvent FromBytes(byte[] response) => new MapRequestEvent(response);
}
