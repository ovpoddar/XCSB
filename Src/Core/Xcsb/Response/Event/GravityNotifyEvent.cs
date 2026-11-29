using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct GravityNotifyEvent : IXEvent<GravityNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Event;
    public uint Window;
    public short X;
    public short Y;
    
    public ref readonly GravityNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<GravityNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.GravityNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public GravityNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<GravityNotifyEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct GravityNotifyEvent : IXEvent<GravityNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 24;

    private GravityNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for GravityNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Event => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[8]);
    public short X => Unsafe.As<byte, short>(ref _data[12]);
    public short Y => Unsafe.As<byte, short>(ref _data[14]);

    public GravityNotifyEvent FromBytes(byte[] response) => new GravityNotifyEvent(response);
}
