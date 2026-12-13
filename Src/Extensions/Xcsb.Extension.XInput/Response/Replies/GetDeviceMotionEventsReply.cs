using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Extension.XInput.Models;
using Xcsb.Generators;
using Xcsb.Models;

namespace Xcsb.Extension.XInput.Response.Replies;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct GetDeviceMotionEventsReply : IXReply<GetDeviceMotionEventsReply, GetDeviceMotionEventsResponse>
{
    private readonly byte[] _data;

    private GetDeviceMotionEventsReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for GetDeviceMotionEventsReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
    public byte XiReplyType => _data[1];
    public uint NumEvents => Unsafe.As<byte, uint>(ref _data[8]);
    public byte NumAxes => _data[12];
    public ValuatorMode DeviceMode => (ValuatorMode)_data[13];

    public ReadOnlyViewer<DeviceTimeCoord> Events
    {
        get
        {
            var len = NumAxes * 4 + 4;
            return new ReadOnlyViewer<DeviceTimeCoord>(_data, 32, (int)NumEvents, 1, _ => len);
        }
    }

    public GetDeviceMotionEventsReply FromBytes(byte[] response) => new GetDeviceMotionEventsReply(response);
}

/*
{
    public readonly ResponseType Reply;
    public readonly ushort Sequence;
    public readonly byte ReplyType;
    public readonly ValuatorMode DeviceMode;
    public readonly DeviceTimeCoord[] Events;

    public GetDeviceMotionEventsReply(Span<byte> result)
    {
        ref readonly var response = ref result.AsStruct<GetDeviceMotionEventsResponse>();
        Reply = response.ResponseHeader.Reply;
        Sequence = response.ResponseHeader.Sequence;
        ReplyType = response.ResponseHeader.GetValue();
        DeviceMode = response.DeviceMode;
        if (response.NumEvents == 0)
            Events = Array.Empty<DeviceTimeCoord>();
        else
        {
            Events = new DeviceTimeCoord[response.NumEvents];
            var eventAxisLength = (int)response.NumEvents * Unsafe.SizeOf<int>();
            var index = 32;
            for (var i = 0; i < Events.Length; i++)
            {
                Events[i] = DeviceTimeCoord.Parse(result.Slice(index, eventAxisLength));
                index += eventAxisLength;
            }
        }
    }

    public bool Verify(in ushort sequence)
    {
        throw new NotImplementedException();
    }

    public GetDeviceMotionEventsReply FromBytes(byte[] response)
    {
        return new GetDeviceMotionEventsReply(response);
    }
}*/