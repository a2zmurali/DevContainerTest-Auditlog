using Microsoft.Extensions.Hosting;
using System.Threading;
using System.Threading.Tasks;
using System;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace AuditMiddlewareSample.Services
{
    public class AuditBackgroundWorker : BackgroundService
    {
        private readonly IAuditQueue _queue;
        private readonly IServiceProvider _provider;
        private readonly ILogger<AuditBackgroundWorker> _logger;
        private const int BatchSize = 50;
        private const int PollDelayMs = 1000;

        public AuditBackgroundWorker(IAuditQueue queue, IServiceProvider provider, ILogger<AuditBackgroundWorker> logger)
        {
            _queue = queue;
            _provider = provider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("AuditBackgroundWorker started");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var batch = await _queue.DequeueBatchAsync(BatchSize);
                    if (batch.Count > 0)
                    {
                        using var scope = _provider.CreateScope();
                        var auditService = scope.ServiceProvider.GetRequiredService<IAuditService>();
                        await auditService.WriteBatchAsync(batch);
                    }
                    else
                    {
                        await Task.Delay(PollDelayMs, stoppingToken);
                    }
                }
                catch (OperationCanceledException) { }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in audit background worker");
                    await Task.Delay(1000, stoppingToken);
                }
            }
        }
    }
}
