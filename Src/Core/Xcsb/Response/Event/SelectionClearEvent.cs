using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct SelectionClearEvent : IXEvent<SelectionClearEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Time;
    public uint Owner;
    public ATOM Selection;

    public ref readonly SelectionClearEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<SelectionClearEvent>();
            if (result.ResponseHeader.Reply != ResponseType.SelectionClear || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public SelectionClearEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<SelectionClearEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct SelectionClearEvent : IXEvent<SelectionClearEvent>
{
    private readonly byte[] _data;
    public const byte Number = 29;

    private SelectionClearEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for SelectionClearEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Time => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Owner => Unsafe.As<byte, uint>(ref _data[8]);
    public uint Selection => Unsafe.As<byte, uint>(ref _data[12]);

    public SelectionClearEvent FromBytes(byte[] response) => new SelectionClearEvent(response);
}
