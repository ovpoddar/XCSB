using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct ClientMessageEvent : IXEvent<ClientMessageEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Window;
    public ATOM Type;
    public ClientMessageData Data;


    public ref readonly ClientMessageEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<ClientMessageEvent>();
        if (result.ResponseHeader.Reply != ResponseType.ClientMessage || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public ClientMessageEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<ClientMessageEvent>();
    }
}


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

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public byte Format => _data[1];
    public uint Window => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Type => Unsafe.As<byte, uint>(ref _data[8]);
    // TODO: field 'data' has type ClientMessageData which can't be represented in c#

    public ClientMessageEvent FromBytes(byte[] response) => new ClientMessageEvent(response);
}
