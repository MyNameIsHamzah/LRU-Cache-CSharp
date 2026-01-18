namespace LruCache.Core;

public class LruCache<TKey, TValue>
{
    private readonly int capacity;
    private readonly Dictionary<TKey, LinkedListNode<CacheItem>> cache;
    private readonly LinkedList<CacheItem>  lruList;
    private readonly object _lock = new object();

    public LruCache(int theCapacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(theCapacity);
        
        capacity = theCapacity;
        cache = new Dictionary<TKey, LinkedListNode<CacheItem>>(capacity);
        lruList = new LinkedList<CacheItem>();
    }

    public TValue Get(TKey key)
    {
        lock (_lock)
        {
            if (cache.TryGetValue(key, out var node))
            {
                //move to MRU
                MoveToFront(node);
                return node.Value.Value;
            }

            throw new KeyNotFoundException();
        }
    }

    public bool TryGet(TKey key, out TValue value)
    {
        lock (_lock)
        {
            if (cache.TryGetValue(key, out var node))
            {
                MoveToFront(node);
                value = node.Value.Value;
                return true;
            }
            value = default!;
            return false;
        }
    }
    public void Put(TKey key, TValue value)
    {
        lock (_lock)
        {
            //check if already exists
            if (cache.TryGetValue(key, out var node))
            {
                //update key
                node.Value.Value = value;
                MoveToFront(node);

            }
            else
            {
                if (cache.Count >= capacity)
                {
                    var lruNode = lruList.Last;
                    if (lruNode != null)
                    {
                        cache.Remove(lruNode.Value.Key);
                        lruList.RemoveLast();
                    }
                }

                var newNode = new LinkedListNode<CacheItem>(new CacheItem(key, value));
                cache.Add(key, newNode);
                lruList.AddFirst(newNode);
            }
        }
    }

    public void Remove(TKey key)
    {
        lock (_lock)
        {
            if (cache.Remove(key, out var node))
            {
                lruList.Remove(node);
            }
        }
    }

    public int ReturnSize()
    {
        lock (_lock)
        {
            return cache.Count;
        }
    }

    public LinkedListNode<CacheItem>? GetMru()
    {
        lock (_lock)
        {
            return lruList.First;
        }
    }

    void MoveToFront(LinkedListNode<CacheItem> node)
    {
            lruList.Remove(node);
            lruList.AddFirst(node);
    }

    public class CacheItem
    {
        public TKey Key { get; }
        public TValue Value { get; set; }

        public CacheItem(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
    
}

