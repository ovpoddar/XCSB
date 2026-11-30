using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct KeymapNotifyEvent : IXEvent<KeymapNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 11;

    private KeymapNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for KeymapNotifyEvent.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ReadOnlySpan<byte> Keys => new ReadOnlySpan<byte>(_data, 1, 31);

    public KeymapNotifyEvent FromBytes(byte[] response) => new KeymapNotifyEvent(response);
}