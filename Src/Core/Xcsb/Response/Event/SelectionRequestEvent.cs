using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct SelectionRequestEvent : IXEvent<SelectionRequestEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Time; // 0 -> current time
    public uint Owner;
    public uint Requestor;
    public ATOM Selection;
    public ATOM Target;
    public ATOM Property;

    public ref readonly SelectionRequestEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<SelectionRequestEvent>();
            if (result.ResponseHeader.Reply != ResponseType.SelectionRequest || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public SelectionRequestEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<SelectionRequestEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct SelectionRequestEvent : IXEvent<SelectionRequestEvent>
{
    private readonly byte[] _data;
    public const byte Number = 30;

    private SelectionRequestEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for SelectionRequestEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Time => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Owner => Unsafe.As<byte, uint>(ref _data[8]);
    public uint Requestor => Unsafe.As<byte, uint>(ref _data[12]);
    public uint Selection => Unsafe.As<byte, uint>(ref _data[16]);
    public uint Target => Unsafe.As<byte, uint>(ref _data[20]);
    public uint Property => Unsafe.As<byte, uint>(ref _data[24]);

    public SelectionRequestEvent FromBytes(byte[] response) => new SelectionRequestEvent(response);
}
