using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public readonly struct AllocColorPlanesReply : IXReply<AllocColorPlanesReply, AllocColorPlanesResponse>
    {
        private readonly byte[] _data;

        private AllocColorPlanesReply(byte[] data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (data.Length < 32)
                throw new ArgumentException("Buffer too small for AllocColorPlanesReply.", nameof(data));
            _data = data;
        }

        public ResponseType ResponseType => (ResponseType)_data[0];
        public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
        private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
        public int ByteSize => checked(32 + (int)Length * 4);
        public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
        private ushort PixelsLen => Unsafe.As<byte, ushort>(ref _data[8]);
        public uint RedMask => Unsafe.As<byte, uint>(ref _data[12]);
        public uint GreenMask => Unsafe.As<byte, uint>(ref _data[16]);
        public uint BlueMask => Unsafe.As<byte, uint>(ref _data[20]);
        public ReadOnlySpan<uint> Pixels => MemoryMarshal.Cast<byte, uint>(new ReadOnlySpan<byte>(_data, 32, ((int)PixelsLen) * 4));

        public AllocColorPlanesReply FromBytes(byte[] response) => new AllocColorPlanesReply(response);
    }
