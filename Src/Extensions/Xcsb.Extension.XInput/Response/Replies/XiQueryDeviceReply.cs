using System;
using System.Runtime.CompilerServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Extension.XInput.Models;
using Xcsb.Generators;

namespace Xcsb.Extension.XInput.Response.Replies;

public struct XiQueryDeviceReply : IXReply<XiQueryDeviceReply, XiQueryDeviceResponse>
{
    private readonly byte[] _data;

    private XiQueryDeviceReply(byte[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (data.Length < 32)
            throw new ArgumentException("Buffer too small for XIQueryDeviceReply.", nameof(data));
        _data = data;
    }

    public ResponseType ResponseType => (ResponseType)_data[0];
    public ushort Sequence => Unsafe.As<byte, ushort>(ref _data[2]);
    public uint Length => Unsafe.As<byte, uint>(ref _data[4]);
    public int ByteSize => checked(32 + (int)Length * 4);
    public bool Verify(in ushort sequence) => ResponseType == ResponseType.Reply && Sequence == sequence;
    public ushort NumInfos => Unsafe.As<byte, ushort>(ref _data[8]);
    public readonly XIDeviceInfo[] DeviceInfos
    {
        get
        {
            if (NumInfos == 0)
                return Array.Empty<XIDeviceInfo>();
            else
            {
                var deviceInfos = new XIDeviceInfo[NumInfos];
                var index = 32;
                for (var i = 0; i < DeviceInfos.Length; i++)
                    DeviceInfos[i] = XIDeviceInfo.Parse(_data[index..], ref index);
                return deviceInfos;
            }
        }
    }
    public XiQueryDeviceReply FromBytes(byte[] response)
    {
        return new XiQueryDeviceReply(response);
    }
}