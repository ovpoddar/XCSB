using System.Collections.Concurrent;

namespace Xcsb.Connection.Infrastructure;

public class ReplyBufferDirectory<TValue>
{
    private ConcurrentDictionary<ushort, ConcurrentDictionary<uint, TValue>> dict;
    private ConcurrentDictionary<ushort, uint> lenCollect;

    public ReplyBufferDirectory()
    {
        dict = new ConcurrentDictionary<ushort, ConcurrentDictionary<uint, TValue>>();
        lenCollect = new ConcurrentDictionary<ushort, uint>();
        lenCollect.TryAdd(0, 0);
    }

    public void Add(ushort key, TValue value, bool update)
    {
        if (!lenCollect.TryGetValue(key, out var index))
        {
            index = 0;
            lenCollect[key] = 0;
        }
        else
        {
            if (update)
                lenCollect[key] = ++index;
        }

        if (!dict.TryGetValue(key, out var inner))
        {
            inner = new ConcurrentDictionary<uint, TValue>();
            dict[key] = inner;
        }

        inner[index] = value;
    }

    public TValue? Get(uint key)
    {
        var index = (ushort)key;
        var lenIndex = (key) >> 16;

        if (!dict.TryGetValue(index, out var dicitem))
            return default;

        if (!dicitem.TryRemove(lenIndex, out var response))
            return default;
        if (dicitem.IsEmpty)
        {
            if (!dict.Remove(index, out _))
                throw new Exception("fail in len");
        }

        return response;
    }

    public void Clear()
    {
        dict.Clear();
        lenCollect.Clear();
    }

    public bool ContainKey(uint key)
    {
        var index = (ushort)key;
        var lenIndex = key >> 16;
        return dict.TryGetValue(index, out var dicItem) && dicItem.ContainsKey(lenIndex);
    }
}