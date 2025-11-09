using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditMiddlewareSample.Models
{
    public class AuditLog
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CorrelationId { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
        public string HttpMethod { get; set; } = string.Empty;
        public string? Route { get; set; }
        public string? Controller { get; set; }
        public string? Action { get; set; }
        public string? Module { get; set; }
        public string? EntityName { get; set; }
        public string? EntityId { get; set; }
        public string Operation { get; set; } = string.Empty;
        public int? StatusCode { get; set; }
        public string? ClientIp { get; set; }
        [Column(TypeName = "nvarchar(max)")]
        public string? RequestBody { get; set; }
        [Column(TypeName = "nvarchar(max)")]
        public string? ResponseBody { get; set; }
        [Column(TypeName = "nvarchar(max)")]
        public string? BeforeState { get; set; }
        [Column(TypeName = "nvarchar(max)")]
        public string? AfterState { get; set; }
    }
}
