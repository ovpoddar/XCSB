using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct PropertyNotifyEvent : IXEvent<PropertyNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Window;
    public uint Atom;
    public uint Time;
    public NotifyState State;

    public ref readonly PropertyNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<PropertyNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.PropertyNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public PropertyNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<PropertyNotifyEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct PropertyNotifyEvent : IXEvent<PropertyNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 28;

    private PropertyNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for PropertyNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Atom => Unsafe.As<byte, uint>(ref _data[8]);
    public uint Time => Unsafe.As<byte, uint>(ref _data[12]);
    public byte State => _data[16];

    public PropertyNotifyEvent FromBytes(byte[] response) => new PropertyNotifyEvent(response);
}
