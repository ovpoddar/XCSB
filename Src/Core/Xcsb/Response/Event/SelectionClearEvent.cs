using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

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

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Time => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Owner => Unsafe.As<byte, uint>(ref _data[8]);
    public ATOM Selection => Unsafe.As<byte, ATOM>(ref _data[12]);

    public SelectionClearEvent FromBytes(byte[] response) => new SelectionClearEvent(response);
}
