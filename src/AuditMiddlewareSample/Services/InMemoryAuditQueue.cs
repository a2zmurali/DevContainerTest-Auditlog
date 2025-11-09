using System.Collections.Concurrent;
using System.Threading.Tasks;
using System.Collections.Generic;
using AuditMiddlewareSample.Models;
using System.Linq;

namespace AuditMiddlewareSample.Services
{
    public class InMemoryAuditQueue : IAuditQueue
    {
        private readonly ConcurrentQueue<AuditLog> _queue = new ConcurrentQueue<AuditLog>();

        public Task EnqueueAsync(AuditLog log)
        {
            _queue.Enqueue(log);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<AuditLog>> DequeueBatchAsync(int maxBatchSize)
        {
            var list = new List<AuditLog>();
            while (list.Count < maxBatchSize && _queue.TryDequeue(out var item))
            {
                list.Add(item);
            }
            return Task.FromResult((IReadOnlyList<AuditLog>)list);
        }
    }
}
