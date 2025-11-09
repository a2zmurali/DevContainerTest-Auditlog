using Microsoft.EntityFrameworkCore;
using AuditMiddlewareSample.Models;

namespace AuditMiddlewareSample.Data
{
    public class AuditDbContext : DbContext
    {
        public AuditDbContext(DbContextOptions<AuditDbContext> options) : base(options) { }
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;
    }
}
