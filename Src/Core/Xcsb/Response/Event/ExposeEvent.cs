using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct ExposeEvent : IXEvent<ExposeEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Window;
    public ushort X;
    public ushort Y;
    public ushort Width;
    public ushort Height;
    public ushort Count;

    public ExposeEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<ExposeEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct ExposeEvent : IXEvent<ExposeEvent>
{
    private readonly byte[] _data;
    public const byte Number = 12;

    private ExposeEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ExposeEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[4]);
    public ushort X => Unsafe.As<byte, ushort>(ref _data[8]);
    public ushort Y => Unsafe.As<byte, ushort>(ref _data[10]);
    public ushort Width => Unsafe.As<byte, ushort>(ref _data[12]);
    public ushort Height => Unsafe.As<byte, ushort>(ref _data[14]);
    public ushort Count => Unsafe.As<byte, ushort>(ref _data[16]);

    public ExposeEvent FromBytes(byte[] response) => new ExposeEvent(response);
}

