using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Masks;
using Xcsb.Response.Contract;

namespace Xcsb.Response.Event;

// TODO: need a way to access similar event in a single type
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct KeyPressEvent : IXEvent<KeyPressEvent>
{
    private readonly byte[] _data;
    public const byte Number = 2;

    private KeyPressEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for KeyPressEvent.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public byte Detail => _data[1];
    public uint Time => Unsafe.As<byte, uint>(ref _data[4]);
    public uint Root => Unsafe.As<byte, uint>(ref _data[8]);
    public uint Event => Unsafe.As<byte, uint>(ref _data[12]);
    public uint Child => Unsafe.As<byte, uint>(ref _data[16]);
    public short RootX => Unsafe.As<byte, short>(ref _data[20]);
    public short RootY => Unsafe.As<byte, short>(ref _data[22]);
    public short EventX => Unsafe.As<byte, short>(ref _data[24]);
    public short EventY => Unsafe.As<byte, short>(ref _data[26]);
    public KeyButMask State => Unsafe.As<byte, KeyButMask>(ref _data[28]);
    public bool SameScreen => _data[30] != 0;

    public KeyPressEvent FromBytes(byte[] response) => new KeyPressEvent(response);
}