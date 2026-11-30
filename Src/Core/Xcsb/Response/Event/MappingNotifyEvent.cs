using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct MappingNotifyEvent : IXEvent<MappingNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 34;

    private MappingNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for MappingNotifyEvent.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public Mapping Request => (Mapping)_data[4];
    public byte FirstKeycode => _data[5];
    public byte Count => _data[6];

    public MappingNotifyEvent FromBytes(byte[] response) => new MappingNotifyEvent(response);
}
