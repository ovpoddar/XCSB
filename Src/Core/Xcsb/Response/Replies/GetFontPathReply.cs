using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Models;
using Xcsb.Response.Contract;
using Xcsb.Response.Replies.Internals;

namespace Xcsb.Response.Replies;

public struct GetFontPathReply : IXReply<GetFontPathReply, GetFontPathResponse>
{
    private readonly byte[] _data;

    private GetFontPathReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for GetFontPathReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    private uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
    private ushort PathLen => Unsafe.As<byte, ushort>(ref _data[8]);
    public StringView Paths => new StringView(_data.AsSpan()[32..], PathLen);
    public GetFontPathReply FromBytes(byte[] response) => new GetFontPathReply(response);
}
// {
//     public ResponseType Reply;
//     public ushort Sequence;
//     public string[] Paths;

//     internal GetFontPathReply(Span<byte> response)
//     {
//         ref readonly var context = ref response.AsStruct<GetFontPathResponse>();
//         Reply = (ResponseType)context.ResponseHeader.Reply;
//         Sequence = context.ResponseHeader.Sequence;
//         if (context.StringLength == 0)
//             Paths = [];
//         else
//         {
//             Paths = new string[context.StringLength];
//             var cursor = Unsafe.SizeOf<GetFontPathResponse>();
//             var i = 0;
//             while (cursor < response.Length)
//             {
//                 var length = response[cursor++];
//                 if (length == 0)
//                     break;

//                 Paths[i++] = cursor + length > response.Length
//                     ? Encoding.UTF8.GetString(response[cursor..])
//                     : Encoding.UTF8.GetString(response.Slice(cursor, length));
//                 cursor += length;
//             }

//             Debug.Assert(i == context.StringLength);
//         }
//     }

//     public GetFontPathReply FromBytes(byte[] response)
//     {
//         return new GetFontPathReply(response);
//     }
// }