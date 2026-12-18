using System;
using Xcsb.Generators;

namespace Xcsb.Extension.XInput.Models;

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