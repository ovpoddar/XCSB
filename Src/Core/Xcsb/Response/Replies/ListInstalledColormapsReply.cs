using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public struct ListInstalledColormapsReply : IXReply<ListInstalledColormapsReply, ListInstalledColormapsResponse>
{
    private readonly byte[] _data;

    private ListInstalledColormapsReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for ListInstalledColormapsReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    private ushort ColormapLen => Unsafe.As<byte, ushort>(ref _data[8]);
    public ReadOnlySpan<uint> Colormap => MemoryMarshal.Cast<byte, uint>(new ReadOnlySpan<byte>(_data, 32, ((int)ColormapLen) * 4));

    public ListInstalledColormapsReply FromBytes(byte[] response) => new ListInstalledColormapsReply(response);
}