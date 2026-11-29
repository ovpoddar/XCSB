using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct ResizeRequestEvent : IXEvent<ResizeRequestEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Window;
    public ushort Width;
    public ushort Height;

    public ref readonly ResizeRequestEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<ResizeRequestEvent>();
            if (result.ResponseHeader.Reply != ResponseType.ResizeRequest || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public ResizeRequestEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<ResizeRequestEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct ResizeRequestEvent : IXEvent<ResizeRequestEvent>
{
    private readonly byte[] _data;
    public const byte Number = 25;

    private ResizeRequestEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ResizeRequestEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[4]);
    public ushort Width => Unsafe.As<byte, ushort>(ref _data[8]);
    public ushort Height => Unsafe.As<byte, ushort>(ref _data[10]);

    public ResizeRequestEvent FromBytes(byte[] response) => new ResizeRequestEvent(response);
}
