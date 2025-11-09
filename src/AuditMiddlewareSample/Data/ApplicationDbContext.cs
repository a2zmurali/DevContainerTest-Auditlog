using Microsoft.EntityFrameworkCore;
using AuditMiddlewareSample.Entities;

namespace AuditMiddlewareSample.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; } = null!;
    }
}
