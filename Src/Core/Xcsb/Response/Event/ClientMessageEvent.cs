using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct ClientMessageEvent : IXEvent<ClientMessageEvent>
{
    private readonly byte[] _data;
    public const byte Number = 33;

    private ClientMessageEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ClientMessageEvent.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public byte Format => _data[1];
    public uint Window => Unsafe.As<byte, uint>(ref _data[4]);
    public ATOM Type => Unsafe.As<byte, ATOM>(ref _data[8]);
    public ClientMessageData Data => Unsafe.As<byte, ClientMessageData>(ref _data[12]);

    public ClientMessageEvent FromBytes(byte[] response) => new ClientMessageEvent(response);
}
