using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct FocusOutEvent : IXEvent<FocusOutEvent>
{
    public readonly ResponseHeader<ResponseType, NotifyDetail> ResponseHeader;
    public int Event;
    public NotifyMode Mode;
    
    public ref readonly FocusOutEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<FocusOutEvent>();
        if (result.ResponseHeader.Reply != ResponseType.FocusOut || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public FocusOutEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<FocusOutEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct FocusOutEvent : IXEvent<FocusOutEvent>
{
    private readonly byte[] _data;
    public const byte Number = 10;

    private FocusOutEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for FocusOutEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public byte Detail => _data[1];
    public uint Event => Unsafe.As<byte, uint>(ref _data[4]);
    public byte Mode => _data[8];

    public FocusOutEvent FromBytes(byte[] response) => new FocusOutEvent(response);
}
