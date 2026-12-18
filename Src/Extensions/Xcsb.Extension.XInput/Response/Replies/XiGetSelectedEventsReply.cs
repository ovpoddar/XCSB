using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Extension.XInput.Models;
using Xcsb.Generators;

namespace Xcsb.Extension.XInput.Response.Replies;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct XIGetSelectedEventsReply : IXReply<XIGetSelectedEventsReply, XIGetSelectedEventsReply>, IVerify
{
    private readonly byte[] _data;

    private XIGetSelectedEventsReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for XIGetSelectedEventsReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
    public ushort NumMasks => Unsafe.As<byte, ushort>(ref _data[8]);
    public readonly EventMask[] Masks
    {
        get
        {
            {
                if (NumMasks == 0)
                    return Array.Empty<EventMask>();
                else
                {
                    var masks = new EventMask[NumMasks];
                    var index = 32;
                    for (var i = 0; i < masks.Length; i++)
                        masks[i] = EventMask.Parse(_data[index..], ref index);

                    return masks;
                }
            }
        }
    }

    public XIGetSelectedEventsReply FromBytes(byte[] response) => new XIGetSelectedEventsReply(response);
}
/*
public struct XiGetSelectedEventsReply: IXReply<XiGetSelectedEventsReply, XiGetSelectedEventsResponse>
{
    public readonly ResponseType Reply;
    public readonly ushort Sequence;
    public readonly EventMask[] Masks;

    internal XiGetSelectedEventsReply(Span<byte> result)
    {
        ref readonly var response = ref result.AsStruct<XiGetSelectedEventsResponse>();
        Reply = response.ResponseHeader.Reply;
        Sequence = response.ResponseHeader.Sequence;
        if (response.NumMasks == 0)
            Masks = Array.Empty<EventMask>();
        else
        {
            Masks = new EventMask[response.NumMasks];
            var index = 32;
            for (var i = 0; i < Masks.Length; i++)
                Masks[i] = EventMask.Parse(result[index..], ref index);
        }
    }

    public bool Verify(in ushort sequence)
    {
        throw new NotImplementedException();
    }

    public XiGetSelectedEventsReply FromBytes(byte[] response)
    {
        return new XiGetSelectedEventsReply(response);
    }
}*/