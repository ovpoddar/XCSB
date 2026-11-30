using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct ColorMapNotifyEvent : IXEvent<ColorMapNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 32;

    private ColorMapNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ColormapNotifyEvent.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Colormap => Unsafe.As<byte, uint>(ref _data[8]);
    public bool New => _data[12] != 0;
    public ColorMapState State => (ColorMapState)_data[13];

    public ColorMapNotifyEvent FromBytes(byte[] response) => new ColorMapNotifyEvent(response);
}