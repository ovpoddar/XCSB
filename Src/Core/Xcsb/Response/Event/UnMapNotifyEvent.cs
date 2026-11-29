using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct UnMapNotifyEvent : IXEvent<UnMapNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Event;
    public uint Window;
    private byte _fromConfigure;
    
    public readonly bool FromConfigure => _fromConfigure == 1;
    
    public ref readonly UnMapNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<UnMapNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.UnMapNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public UnMapNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<UnMapNotifyEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct UnmapNotifyEvent : IXEvent<UnmapNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 18;

    private UnmapNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for UnmapNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Event => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[8]);
    public bool FromConfigure => _data[12] != 0;

    public UnmapNotifyEvent FromBytes(byte[] response) => new UnmapNotifyEvent(response);
}
