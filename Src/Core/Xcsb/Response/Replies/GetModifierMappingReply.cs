using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public struct GetModifierMappingReply:IXReply<GetModifierMappingReply, GetModifierMappingResponse>
{
        private readonly byte[] _data;

        private GetModifierMappingReply(byte[] data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (data.Length < 32)
                throw new ArgumentException("Buffer too small for GetModifierMappingReply.", nameof(data));
            _data = data;
        }

        public ResponseType ResponseType => (ResponseType)_data[0];
        public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
        private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
        public int ByteSize => checked(32 + (int)Length * 4);
        public byte KeycodesPerModifier => _data[1];
        public ReadOnlySpan<byte> Keycodes => new ReadOnlySpan<byte>(_data, 32, KeycodesPerModifier * 8);

        public GetModifierMappingReply FromBytes(byte[] response) => new GetModifierMappingReply(response);
    }