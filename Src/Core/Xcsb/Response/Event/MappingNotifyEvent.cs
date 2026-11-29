using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct MappingNotifyEvent : IXEvent<MappingNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public Mapping Request;
    public byte FirstKeyCode;
    public byte Count;

    public ref readonly MappingNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<MappingNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.MappingNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public MappingNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<MappingNotifyEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct MappingNotifyEvent : IXEvent<MappingNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 34;

    private MappingNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for MappingNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public byte Request => _data[4];
    public byte FirstKeycode => _data[5];
    public byte Count => _data[6];

    public MappingNotifyEvent FromBytes(byte[] response) => new MappingNotifyEvent(response);
}
