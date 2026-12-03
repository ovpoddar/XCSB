using System.Runtime.CompilerServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public readonly struct GetPropertyReply:IXReply<GetPropertyReply,GetPropertyResponse>
{
        private readonly byte[] _data;

        private GetPropertyReply(byte[] data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (data.Length < 32)
                throw new ArgumentException("Buffer too small for GetPropertyReply.", nameof(data));
            _data = data;
        }

        public ResponseType ResponseType => (ResponseType)_data[0];
        public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
        private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
        public int ByteSize => checked(32 + (int)Length * 4);
        public byte Format => _data[1];
        public uint Type => Unsafe.As<byte, uint>(ref _data[8]);
        public uint BytesAfter => Unsafe.As<byte, uint>(ref _data[12]);
        private uint ValueLen => Unsafe.As<byte, uint>(ref _data[16]);
        public ReadOnlySpan<byte> Value => new ReadOnlySpan<byte>(_data, 32, (int)ValueLen * (Format / 8));

        public GetPropertyReply FromBytes(byte[] response) => new GetPropertyReply(response);
    }