using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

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

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Time => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Owner => Unsafe.As<byte, uint>(ref _data[8]);
    public uint Requestor => Unsafe.As<byte, uint>(ref _data[12]);
    public ATOM Selection => Unsafe.As<byte, ATOM>(ref _data[16]);
    public ATOM Target => Unsafe.As<byte, ATOM>(ref _data[20]);
    public ATOM Property => Unsafe.As<byte, ATOM>(ref _data[24]);

    public SelectionRequestEvent FromBytes(byte[] response) => new SelectionRequestEvent(response);
}
