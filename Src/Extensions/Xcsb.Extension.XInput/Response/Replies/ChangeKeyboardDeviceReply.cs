using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Response.Contract;
using Xcsb.Extension.XInput.Models;

namespace Xcsb.Extension.XInput.Response.Replies;

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 32)]
public readonly struct ChangeKeyboardDeviceReply : IXReply<ChangeKeyboardDeviceReply, ChangeKeyboardDeviceReply>, IVerify
{
    public readonly ResponseHeader<ResponseType, byte> ResponseHeader;
    public readonly uint Length;
    public readonly byte Status;

    public bool Verify(in ushort sequence)
    {
        return ResponseHeader.Verify(sequence) && ResponseHeader.Reply == ResponseType.Reply;
    }

    [method: MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ChangeKeyboardDeviceReply FromBytes(byte[] response)
    {
        return response.AsSpan().ToStruct<ChangeKeyboardDeviceReply>();
    }
}