using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public struct CreateNotifyEvent : IXEvent<CreateNotifyEvent>
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public uint Parent;
    public uint Window;
    public short X;
    public short Y;
    public ushort Width;
    public ushort Height;
    public ushort BorderWidth;
    private byte _overrideRedirect;

    public bool OverrideRedirect => _overrideRedirect == 1;

    public readonly bool Verify()
    {
        return ResponseHeader.Reply == ResponseType.CreateNotify && //this.ResponseHeader.Sequence == sequence &&
               ResponseHeader.GetValue() == 0;
    }

    public CreateNotifyEvent FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<CreateNotifyEvent>();
    }
}


[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct CreateNotifyEvent : IXEvent<CreateNotifyEvent>
{
    private readonly byte[] _data;
    public const byte Number = 16;

    private CreateNotifyEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for CreateNotifyEvent.", nameof(data));
        _data = data;
    }

    public byte ResponseType => _data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Parent => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Window => Unsafe.As<byte, uint>(ref _data[8]);
    public short X => Unsafe.As<byte, short>(ref _data[12]);
    public short Y => Unsafe.As<byte, short>(ref _data[14]);
    public ushort Width => Unsafe.As<byte, ushort>(ref _data[16]);
    public ushort Height => Unsafe.As<byte, ushort>(ref _data[18]);
    public ushort BorderWidth => Unsafe.As<byte, ushort>(ref _data[20]);
    public bool OverrideRedirect => _data[22] != 0;

    public CreateNotifyEvent FromBytes(byte[] response) => new CreateNotifyEvent(response);
}