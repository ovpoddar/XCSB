using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct ReParentNotifyEvent : IXEvent<ReParentNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Event;
    public uint Window;
    public uint Parent;
    public short X;
    public short Y;
    public bool OverrideRedirect;

    public ref readonly ReParentNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<ReParentNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.ReParentNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public ReParentNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<ReParentNotifyEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct ReparentNotifyEvent : IXEvent<ReparentNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 21;

    private ReparentNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ReparentNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Event => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[8]);
    public uint Parent => Unsafe.As<byte, uint>(ref _data[12]);
    public short X => Unsafe.As<byte, short>(ref _data[16]);
    public short Y => Unsafe.As<byte, short>(ref _data[18]);
    public bool OverrideRedirect => _data[20] != 0;

    public ReparentNotifyEvent FromBytes(byte[] response) => new ReparentNotifyEvent(response);
}
