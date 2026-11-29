using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct ConfigureNotifyEvent : IXEvent<ConfigureNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Event;
    public uint Window;
    public uint AboveSibling;
    public short X;
    public short Y;
    public ushort Width;
    public ushort Height;
    public ushort BorderWidth;
    public byte OverrideRedirect;


    public ref readonly ConfigureNotifyEvent Cast(Span<byte> response)
    {
        ref readonly var result = ref response.AsStruct<ConfigureNotifyEvent>();
            if (result.ResponseHeader.Reply != ResponseType.ConfigureNotify || response.Length != 32)
            throw new Exception("Invalid response");
        return ref result;
    }

    public ConfigureNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<ConfigureNotifyEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct ConfigureNotifyEvent : IXEvent<ConfigureNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 22;

    private ConfigureNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ConfigureNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Event => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[8]);
    public uint AboveSibling => Unsafe.As<byte, uint>(ref _data[12]);
    public short X => Unsafe.As<byte, short>(ref _data[16]);
    public short Y => Unsafe.As<byte, short>(ref _data[18]);
    public ushort Width => Unsafe.As<byte, ushort>(ref _data[20]);
    public ushort Height => Unsafe.As<byte, ushort>(ref _data[22]);
    public ushort BorderWidth => Unsafe.As<byte, ushort>(ref _data[24]);
    public bool OverrideRedirect => _data[26] != 0;

    public ConfigureNotifyEvent FromBytes(byte[] response) => new ConfigureNotifyEvent(response);
}
