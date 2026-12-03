using System.Runtime.CompilerServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public struct QueryKeymapReply : IXReply<QueryKeymapReply, QueryKeymapResponse>
  {
        private readonly byte[] _data;

        private QueryKeymapReply(byte[] data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (data.Length < 40)
                throw new ArgumentException("Buffer too small for QueryKeymapReply.", nameof(data));
            _data = data;
        }

        public ResponseType ResponseType => (ResponseType)_data[0];
        public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
        private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
        public int ByteSize => checked(32 + (int)Length * 4);
        public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
        public ReadOnlySpan<byte> Keys => new ReadOnlySpan<byte>(_data, 8, 32);

        public QueryKeymapReply FromBytes(byte[] response) => new QueryKeymapReply(response);
    }
