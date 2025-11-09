using System.Threading.Tasks;
using AuditMiddlewareSample.Models;
using System.Collections.Generic;

namespace AuditMiddlewareSample.Services
{
    public interface IAuditService
    {
        Task WriteBatchAsync(IEnumerable<AuditLog> logs);
    }
}
