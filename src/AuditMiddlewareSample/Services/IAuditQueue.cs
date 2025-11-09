using System.Threading.Tasks;
using AuditMiddlewareSample.Models;
using System.Collections.Generic;

namespace AuditMiddlewareSample.Services
{
    public interface IAuditQueue
    {
        Task EnqueueAsync(AuditLog log);
        Task<IReadOnlyList<AuditLog>> DequeueBatchAsync(int maxBatchSize);
    }
}
