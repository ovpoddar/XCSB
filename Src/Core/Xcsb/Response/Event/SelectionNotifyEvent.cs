using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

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

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Time => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Requestor => Unsafe.As<byte, uint>(ref _data[8]);
    public ATOM Selection => Unsafe.As<byte, ATOM>(ref _data[12]);
    public ATOM Target => Unsafe.As<byte, ATOM>(ref _data[16]);
    public ATOM Property => Unsafe.As<byte, ATOM>(ref _data[20]);

    public SelectionNotifyEvent FromBytes(byte[] response) => new SelectionNotifyEvent(response);
}
