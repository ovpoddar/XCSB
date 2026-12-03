using System.Runtime.CompilerServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public readonly struct GetPointerMappingReply : IXReply<GetPointerMappingReply, GetPointerMappingResponse>
{
        private readonly byte[] _data;

        private GetPointerMappingReply(byte[] data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (data.Length < 32)
                throw new ArgumentException("Buffer too small for GetPointerMappingReply.", nameof(data));
            _data = data;
        }

        public ResponseType ResponseType => (ResponseType)_data[0];
        public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
        private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
        public int ByteSize => checked(32 + (int)Length * 4);
        public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
        private byte MapLen => _data[1];
        public ReadOnlySpan<byte> Map => new ReadOnlySpan<byte>(_data, 32, (int)MapLen);

        public GetPointerMappingReply FromBytes(byte[] response) => new GetPointerMappingReply(response);
    }