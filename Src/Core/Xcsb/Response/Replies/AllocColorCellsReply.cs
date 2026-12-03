using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

 [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public readonly struct AllocColorCellsReply : IXReply<AllocColorCellsReply, AllocColorCellsResponse>
    {
        private readonly byte[] _data;

        private AllocColorCellsReply(byte[] data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (data.Length < 32)
                throw new ArgumentException("Buffer too small for AllocColorCellsReply.", nameof(data));
            _data = data;
        }

        public ResponseType ResponseType => (ResponseType)_data[0];
        public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
        private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
        private ushort PixelsLen => Unsafe.As<byte, ushort>(ref _data[8]);
        private ushort MasksLen => Unsafe.As<byte, ushort>(ref _data[10]);
        public ReadOnlySpan<uint> Pixels => MemoryMarshal.Cast<byte, uint>(new ReadOnlySpan<byte>(_data, 32, PixelsLen * 4));
        public ReadOnlySpan<ushort> Masks => MemoryMarshal.Cast<byte, ushort>(new ReadOnlySpan<byte>(_data, 32 + PixelsLen * 4, MasksLen * 4));

        public AllocColorCellsReply FromBytes(byte[] response) => new AllocColorCellsReply(response);
    }
