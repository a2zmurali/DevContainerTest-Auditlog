using Microsoft.AspNetCore.Mvc.Filters;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System;
using Microsoft.Extensions.DependencyInjection;
using AuditMiddlewareSample.Data;
using System.Linq;
using Microsoft.AspNetCore.Http;
using AuditMiddlewareSample.Models;
using AuditMiddlewareSample.Services;

namespace AuditMiddlewareSample.Filters
{
    public class AuditActionFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Attempt to capture 'before' state for update/delete if an id route value exists
            object? beforeState = null;
            string? entityId = null;
            string? entityName = null;

            var httpMethod = context.HttpContext.Request.Method;
            bool shouldCaptureBefore = httpMethod.Equals("PUT", StringComparison.OrdinalIgnoreCase)
                                        || httpMethod.Equals("PATCH", StringComparison.OrdinalIgnoreCase)
                                        || httpMethod.Equals("DELETE", StringComparison.OrdinalIgnoreCase);

            if (shouldCaptureBefore)
            {
                // naive id detection
                if (context.RouteData.Values.TryGetValue("id", out var idObj))
                {
                    entityId = idObj?.ToString();
                }
                else if (context.ActionArguments.TryGetValue("id", out var idArg))
                {
                    entityId = idArg?.ToString();
                }
            }

            if (!string.IsNullOrEmpty(entityId))
            {
                // Try to fetch entity from ApplicationDbContext if it exists
                var db = context.HttpContext.RequestServices.GetService<ApplicationDbContext>();
                if (db != null)
                {
                    // Try Products as example - in real app map entity type via attribute
                    if (int.TryParse(entityId, out var intId))
                    {
                        var product = await db.Products.FindAsync(intId);
                        if (product != null)
                        {
                            beforeState = product;
                            entityName = nameof(product);
                        }
                    }
                }
            }

            var executed = await next();

            object? afterState = null;
            if (executed.Result is ObjectResult objResult)
            {
                afterState = objResult.Value;
            }

            // If this action had a correlation id stored by middleware, we can enrich the queued audit log.
            if (context.HttpContext.Items.TryGetValue("CorrelationId", out var corr) && corr is Guid corrId)
            {
                var queue = context.HttpContext.RequestServices.GetService<IAuditQueue>();
                if (queue != null)
                {
                    // Create an enrichment record to append before/after for the last enqueued item with the correlation id.
                    // For simplicity, we create a new AuditLog record with before/after - the background worker will insert all records.
                    var audit = new AuditLog
                    {
                        CorrelationId = corrId,
                        Timestamp = DateTimeOffset.UtcNow,
                        Operation = MapOperation(context.HttpContext.Request.Method),
                        EntityId = entityId,
                        EntityName = entityName,
                        BeforeState = beforeState == null ? null : JsonSerializer.Serialize(beforeState),
                        AfterState = afterState == null ? null : JsonSerializer.Serialize(afterState),
                        HttpMethod = context.HttpContext.Request.Method,
                        Route = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString,
                    };
                    await queue.EnqueueAsync(audit);
                }
            }
        }

        private string MapOperation(string method)
        {
            return method.ToUpperInvariant() switch
            {
                "POST" => "Create",
                "PUT" => "Update",
                "PATCH" => "Update",
                "DELETE" => "Delete",
                "GET" => "Read",
                _ => "Other"
            };
        }
    }
}
