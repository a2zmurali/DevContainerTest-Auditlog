using System.Threading.Tasks;
using AuditMiddlewareSample.Models;
using AuditMiddlewareSample.Data;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AuditMiddlewareSample.Services
{
    public class AuditService : IAuditService
    {
        private readonly AuditDbContext _db;
        public AuditService(AuditDbContext db)
        {
            _db = db;
        }

        public async Task WriteBatchAsync(IEnumerable<AuditLog> logs)
        {
            if (logs == null) return;
            await _db.AuditLogs.AddRangeAsync(logs);
            await _db.SaveChangesAsync();
        }
    }
}
