using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct DestroyNotifyEvent : IXEvent<DestroyNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Event;
    public uint Window;

    public ref readonly DestroyNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<DestroyNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.DestroyNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public DestroyNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<DestroyNotifyEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct DestroyNotifyEvent : IXEvent<DestroyNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 17;

    private DestroyNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for DestroyNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Event => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[8]);

    public DestroyNotifyEvent FromBytes(byte[] response) => new DestroyNotifyEvent(response);
}