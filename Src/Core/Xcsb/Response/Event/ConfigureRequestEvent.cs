using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct ConfigureRequestEvent : IXEvent<ConfigureRequestEvent>
{
    public readonly ResponseHeader<ResponseType, StackMode> ResponseHeader;
    public uint Parent;
    public uint Window;
    public uint Sibling;
    public short X;
    public short Y;
    public ushort Width;
    public ushort Height;
    public ushort BorderWidth;
    public ushort ValueMask;

    public ref readonly ConfigureRequestEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<ConfigureRequestEvent>();
        if (result.ResponseHeader.Reply != ResponseType.ConfigureRequest || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public ConfigureRequestEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<ConfigureRequestEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct ConfigureRequestEvent : IXEvent<ConfigureRequestEvent>
{
    private readonly byte[] _data;
    public const byte Number = 23;

    private ConfigureRequestEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ConfigureRequestEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public byte StackMode => _data[1];
    public uint Parent => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[8]);
    public uint Sibling => Unsafe.As<byte, uint>(ref _data[12]);
    public short X => Unsafe.As<byte, short>(ref _data[16]);
    public short Y => Unsafe.As<byte, short>(ref _data[18]);
    public ushort Width => Unsafe.As<byte, ushort>(ref _data[20]);
    public ushort Height => Unsafe.As<byte, ushort>(ref _data[22]);
    public ushort BorderWidth => Unsafe.As<byte, ushort>(ref _data[24]);
    public ushort ValueMask => Unsafe.As<byte, ushort>(ref _data[26]);

    public ConfigureRequestEvent FromBytes(byte[] response) => new ConfigureRequestEvent(response);
}
