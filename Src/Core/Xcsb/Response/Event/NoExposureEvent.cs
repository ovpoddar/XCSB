using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct NoExposureEvent : IXEvent<NoExposureEvent>
{
    private readonly byte[] _data;
    public const byte Number = 14;

    private NoExposureEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for NoExposureEvent.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Drawable => Unsafe.As<byte, uint>(ref _data[4]);
    public ushort MinorOpcode => Unsafe.As<byte, ushort>(ref _data[8]);
    public byte MajorOpcode => _data[10];

    public NoExposureEvent FromBytes(byte[] response) => new NoExposureEvent(response);
}
