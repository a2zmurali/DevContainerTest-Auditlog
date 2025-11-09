using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.IO;
using System.Text;
using System;
using AuditMiddlewareSample.Services;
using System.Text.Json;
using System.Linq;
using Microsoft.Extensions.Primitives;

namespace AuditMiddlewareSample.Middleware
{
    public class AuditMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IAuditQueue _queue;

        public AuditMiddleware(RequestDelegate next, IAuditQueue queue)
        {
            _next = next;
            _queue = queue;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var correlationId = Guid.NewGuid();
            context.Items["CorrelationId"] = correlationId;

            // Read request body
            context.Request.EnableBuffering();
            string requestBody = string.Empty;
            if (context.Request.ContentLength > 0 && context.Request.Body.CanSeek)
            {
                context.Request.Body.Position = 0;
                using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                requestBody = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;
            }

            // Capture original response body
            var originalBodyStream = context.Response.Body;
            using var responseBodyStream = new MemoryStream();
            context.Response.Body = responseBodyStream;

            var start = DateTimeOffset.UtcNow;
            await _next(context); // execute next middleware

            // Read response
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            string responseBody = string.Empty;
            using (var reader = new StreamReader(context.Response.Body, Encoding.UTF8, leaveOpen: true))
            {
                responseBody = await reader.ReadToEndAsync();
            }
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            await responseBodyStream.CopyToAsync(originalBodyStream);

            // Build audit record
            var httpMethod = context.Request.Method;
            var route = context.Request.Path + context.Request.QueryString;
            var userId = context.User?.Claims.FirstOrDefault(c => c.Type == "sub")?.Value
                         ?? context.User?.Claims.FirstOrDefault(c => c.Type == "userid")?.Value;
            var userName = context.User?.Identity?.Name;
            var statusCode = context.Response?.StatusCode;
            context.Connection.RemoteIpAddress.ToString();
            var clientIp = context.Connection.RemoteIpAddress?.ToString();

            var audit = new AuditMiddlewareSample.Models.AuditLog
            {
                CorrelationId = correlationId,
                UserId = userId,
                UserName = userName,
                Timestamp = start,
                HttpMethod = httpMethod,
                Route = route,
                StatusCode = statusCode,
                ClientIp = clientIp,
                RequestBody = string.IsNullOrWhiteSpace(requestBody) ? null : requestBody,
                ResponseBody = string.IsNullOrWhiteSpace(responseBody) ? null : responseBody,
                Operation = MapOperation(httpMethod)
            };

            await _queue.EnqueueAsync(audit);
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
