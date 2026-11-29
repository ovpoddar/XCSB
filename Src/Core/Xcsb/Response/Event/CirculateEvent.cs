using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct CirculateNotifyEvent : IXEvent<CirculateNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Event;
    public uint Window;
    private readonly uint _pad1;
    public Place Place;

    public ref readonly CirculateNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<CirculateNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.CirculateNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public CirculateNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<CirculateNotifyEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct CirculateNotifyEvent : IXEvent<CirculateNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 26;

    private CirculateNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for CirculateNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Event => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[8]);
    public byte Place => _data[16];

    public CirculateNotifyEvent FromBytes(byte[] response) => new CirculateNotifyEvent(response);
}

