using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public readonly struct ListPropertiesReply : IXReply<ListPropertiesReply, ListPropertiesResponse>
{
        private readonly byte[] _data;

        private ListPropertiesReply(byte[] data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (data.Length < 32)
                throw new ArgumentException("Buffer too small for ListPropertiesReply.", nameof(data));
            _data = data;
        }

        public ResponseType ResponseType => (ResponseType)_data[0];
        public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
        private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
        public int ByteSize => checked(32 + (int)Length * 4);
        private ushort AtomsLen => Unsafe.As<byte, ushort>(ref _data[8]);
        public ReadOnlySpan<uint> Atoms => MemoryMarshal.Cast<byte, uint>(new ReadOnlySpan<byte>(_data, 32, ((int)AtomsLen) * 4));

        public ListPropertiesReply FromBytes(byte[] response) => new ListPropertiesReply(response);
    }