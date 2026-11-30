using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Response.Contract;
using Xcsb.Masks;
using Xcsb.Models;
using Xcsb.Response.Contract;
using Xcsb.Connection.Helpers;

namespace Xcsb.Response.Event;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct ButtonPressEvent : IXEvent<ButtonPressEvent>
{
    private readonly byte[] _data;
    public const byte Number = 4;

    private ButtonPressEvent(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ButtonPressEvent.", nameof(data));
        _data = data;
    }

    public readonly ResponseType ResponseType => (ResponseType)_data[0];
    public readonly ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public readonly Button Detail => (Button)_data[1];
    public readonly uint Time => Unsafe.As<byte, uint>(ref _data[4]);
    public readonly uint Root => Unsafe.As<byte, uint>(ref _data[8]);
    public readonly uint Event => Unsafe.As<byte, uint>(ref _data[12]);
    public readonly uint Child => Unsafe.As<byte, uint>(ref _data[16]);
    public readonly short RootX => Unsafe.As<byte, short>(ref _data[20]);
    public readonly short RootY => Unsafe.As<byte, short>(ref _data[22]);
    public readonly short EventX => Unsafe.As<byte, short>(ref _data[24]);
    public readonly short EventY => Unsafe.As<byte, short>(ref _data[26]);
    public readonly KeyButMask State => Unsafe.As<byte, KeyButMask>(ref _data[28]);
    public readonly bool SameScreen => _data[30] != 0;
 
    public ButtonPressEvent FromBytes(byte[] response) => new ButtonPressEvent(response);
}
