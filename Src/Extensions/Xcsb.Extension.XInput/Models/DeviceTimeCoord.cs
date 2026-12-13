using System;
using Xcsb.Generators;

namespace Xcsb.Extension.XInput.Models;

// public struct DeviceTimeCoord : IViewable<DeviceTimeCoord>
// {
//     public uint Time;
//     public int[] AxisValues;
//
//     public static DeviceTimeCoord Parse(Span<byte> buffer, int axisLength) =>
//
//
//     public DeviceTimeCoord View(ReadOnlySpan<byte> buffer) =>
//         new DeviceTimeCoord()
//         {
//             Time = MemoryMarshal.Read<uint>(buffer[0..4]),
//             AxisValues = MemoryMarshal.Cast<byte, int>(buffer.Slice(4, axisLength * 4)),
//         };
// }
[BinaryItem]
public readonly
#if NET9_0_OR_GREATER
 ref
#endif
    partial struct DeviceTimeCoord
{
    [BinaryField(0)] public partial uint Time { get; }
    [BinaryPayload] public partial ReadOnlySpan<int> Axes { get; }
}