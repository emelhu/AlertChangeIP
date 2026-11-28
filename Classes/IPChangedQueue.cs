using System;
using System.Collections.Generic;
using System.Text;

namespace AlertChangeIP.Classes
{
    public sealed class IPChangedQueue
    {
        private static readonly Lazy<IPChangedQueue> _instance = new(() => new IPChangedQueue());
        private readonly object _syncRoot = new();

        private readonly Queue<IPChangedItem> ipChanges = new();

        public static IPChangedQueue instance => _instance.Value;

        private IPChangedQueue()
        {
        }

        public void Enqueue(IPChangedItem ipChange)
        {
            lock (_syncRoot)
            {
                ipChanges.Enqueue(ipChange);
            }
        }

        public bool TryDequeue(out IPChangedItem? ipChange)
        {
            lock (_syncRoot)
            {
                if (ipChanges.Count > 0)
                {
                    ipChange = ipChanges.Dequeue();
                    return true;
                }

                ipChange = null;
                return false;
            }
        }

        public bool TryPeek(out IPChangedItem? ipChange)
        {
            lock (_syncRoot)
            {
                if (ipChanges.Count > 0)
                {
                    ipChange = ipChanges.Peek();
                    return true;
                }

                ipChange = null;
                return false;
            }
        }

        public int Count
        {
            get
            {
                lock (_syncRoot)
                {
                    return ipChanges.Count;
                }
            }
        }
    }

    //

    public class IPChangedItem
    {
        public string IPAddress { get; set; }
        public DateTime Timestamp { get; set; }
        public IPChangedItem(string ipAddress, DateTime timestamp)
        {
            IPAddress = ipAddress;
            Timestamp = timestamp;
        }
    }
}
