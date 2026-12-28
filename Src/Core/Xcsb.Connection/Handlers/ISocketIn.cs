using System.Buffers;
using System.Collections.Concurrent;
using Xcsb.Connection.Helpers;
using Xcsb.Connection.Infrastructure;
using Xcsb.Connection.Models;
using Xcsb.Connection.Response;
using Xcsb.Connection.Response.Contract;

namespace Xcsb.Connection.Handlers;

internal interface ISocketIn
{
    ArrayPool<byte> BufferPool { get; }
    ConcurrentQueue<(byte[], MappingDetails)> BufferEvents { get; }
    ReplyBufferDirectory<(byte[], int, MappingDetails)> ReplyBuffer { get; }
    
    void ComputeResponse(byte[] buffer, MappingDetails responseType);
    ValueTask<byte[]> ComputeResponseAsync(byte[] buffer, CancellationToken token = default);
    byte[] ComposeEvent(byte[] buffer);
    ValueTask<byte[]> ComposeEventAsync(byte[] buffer, CancellationToken token = default);
    void FlushSocket();
    void FlushSocket(uint outProtoSequence, bool shouldThrowOnError);
    GenericError? GetVoidRequestResponse(ResponseProto response);
    int Received(scoped in Span<byte> buffer, bool readAll = true);
    Task<int> ReceivedAsync(Memory<byte> buffer, CancellationToken token = default);

    (byte[], MappingDetails) ReceivedResponseSpan<T, InternalType>(uint sequence, int timeOut = 1000)
        where T : struct, IXReply<T, InternalType> where InternalType : unmanaged, IVerify;

    Task<(byte[], MappingDetails)> ReceivedResponseSpanAsync<T, InternalType>(uint sequence,
        CancellationToken token = default) where T : struct, IXReply<T, InternalType>
        where InternalType : unmanaged, IVerify;

    Task<(MappingDetails?, byte[])> FlushAsync(CancellationToken token = default);
}