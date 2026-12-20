using Microsoft.Extensions.Options;
using System.Globalization;

namespace FoodDelivery.Api.RateLimiting;

public sealed class AdaptiveRateLimitUpdater(
    AdaptiveRateLimitService rateLimitService,
    IOptions<AdaptiveRateLimitOptions> options) : BackgroundService
{
    private readonly AdaptiveRateLimitOptions _options = options.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!string.IsNullOrWhiteSpace(_options.MetricsCsvPath))
        {
            await File.WriteAllTextAsync(
                _options.MetricsCsvPath,
                "timestamp,actual_rps,predicted_rps,slope,adaptive_limit,http_200,http_429,avg_latency_ms\n",
                stoppingToken);
        }

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var snapshot = rateLimitService.RecalculateAndReset();

            if (!string.IsNullOrWhiteSpace(_options.MetricsCsvPath))
            {
                string line = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0:HH:mm:ss},{1},{2:F2},{3:F2},{4},{5},{6},{7:F2}\n",
                    snapshot.TimestampUtc,
                    snapshot.ActualRps,
                    snapshot.PredictedRps,
                    snapshot.Slope,
                    snapshot.AdaptiveLimit,
                    snapshot.Http200Count,
                    snapshot.Http429Count,
                    snapshot.AvgLatencyMs);

                await File.AppendAllTextAsync(_options.MetricsCsvPath, line, stoppingToken);
            }
        }
    }
}
