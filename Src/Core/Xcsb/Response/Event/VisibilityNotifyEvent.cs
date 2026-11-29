using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct VisibilityNotifyEvent : IXEvent<VisibilityNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Window;
    public Visibility State;

    public ref readonly VisibilityNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<VisibilityNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.VisibilityNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public VisibilityNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<VisibilityNotifyEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct VisibilityNotifyEvent : IXEvent<VisibilityNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 15;

    private VisibilityNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for VisibilityNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[4]);
    public byte State => _data[8];

    public VisibilityNotifyEvent FromBytes(byte[] response) => new VisibilityNotifyEvent(response);
}