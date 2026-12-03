using System.Runtime.CompilerServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public struct GetKeyboardControlReply: IXReply<GetKeyboardControlReply, GetKeyboardControlResponse>
{
        private readonly byte[] _data;

        private GetKeyboardControlReply(byte[] data)
        {
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (data.Length < 52)
                throw new ArgumentException("Buffer too small for GetKeyboardControlReply.", nameof(data));
            _data = data;
        }

        public ResponseType ResponseType => (ResponseType)_data[0];
        public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
        private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
        public int ByteSize => checked(32 + (int)Length * 4);
        public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
        public AutoRepeatMode GlobalAutoRepeat => (AutoRepeatMode)_data[1];
        public uint LedMask => Unsafe.As<byte, uint>(ref _data[8]);
        public byte KeyClickPercent => _data[12];
        public byte BellPercent => _data[13];
        public ushort BellPitch => Unsafe.As<byte, ushort>(ref _data[14]);
        public ushort BellDuration => Unsafe.As<byte, ushort>(ref _data[16]);
        public ReadOnlySpan<byte> AutoRepeats => new ReadOnlySpan<byte>(_data, 20, 32);

        public GetKeyboardControlReply FromBytes(byte[] response) => new GetKeyboardControlReply(response);
    }