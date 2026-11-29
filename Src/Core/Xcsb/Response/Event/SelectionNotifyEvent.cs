using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct SelectionNotifyEvent : IXEvent<SelectionNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Time;
    public uint Requestor;
    public ATOM Selection;
    public ATOM Target;
    public ATOM Property;

    public ref readonly SelectionNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<SelectionNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.SelectionNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public SelectionNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<SelectionNotifyEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct SelectionNotifyEvent : IXEvent<SelectionNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 31;

    private SelectionNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for SelectionNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Time => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Requestor => Unsafe.As<byte, uint>(ref _data[8]);
    public uint Selection => Unsafe.As<byte, uint>(ref _data[12]);
    public uint Target => Unsafe.As<byte, uint>(ref _data[16]);
    public uint Property => Unsafe.As<byte, uint>(ref _data[20]);

    public SelectionNotifyEvent FromBytes(byte[] response) => new SelectionNotifyEvent(response);
}
