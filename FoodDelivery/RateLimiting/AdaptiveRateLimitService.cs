using Microsoft.Extensions.Options;
using System.Diagnostics;

namespace FoodDelivery.Api.RateLimiting;

public sealed class AdaptiveRateLimitService
{
    private readonly AdaptiveRateLimitOptions _options;
    private readonly double[] _rpsHistory;
    private int _head;
    private int _count;

    // Потокобезпечні лічильники за поточну секунду
    private int _currentSecondRequests;
    private int _currentSecondAccepted;
    private int _currentSecondRejected;
    private long _currentSecondLatencyTicks;

    // Поточний динамічний ліміт (оновлюється раз на секунду)
    private int _currentLimit;

    public int CurrentLimit => Volatile.Read(ref _currentLimit);

    public AdaptiveRateLimitService(IOptions<AdaptiveRateLimitOptions> options)
    {
        _options = options.Value;
        _rpsHistory = new double[_options.WindowSize];
        _currentLimit = _options.BaseLimit;
    }

    /// <summary>
    /// Перевіряє, чи може запит пройти в межах поточного адаптивного ліміту.
    /// </summary>
    public bool TryAcquire()
    {
        int total = Interlocked.Increment(ref _currentSecondRequests);
        if (total <= Volatile.Read(ref _currentLimit))
        {
            Interlocked.Increment(ref _currentSecondAccepted);
            return true;
        }

        Interlocked.Increment(ref _currentSecondRejected);
        return false;
    }

    public void RecordLatency(long elapsedTicks)
    {
        Interlocked.Add(ref _currentSecondLatencyTicks, elapsedTicks);
    }

    /// <summary>
    /// Викликається раз на секунду: оновлює вікно, рахує МНК, екстраполює тренд і коригує ліміт.
    /// </summary>
    public RateLimitSnapshot RecalculateAndReset()
    {
        int totalRps = Interlocked.Exchange(ref _currentSecondRequests, 0);
        int accepted = Interlocked.Exchange(ref _currentSecondAccepted, 0);
        int rejected = Interlocked.Exchange(ref _currentSecondRejected, 0);
        long totalLatencyTicks = Interlocked.Exchange(ref _currentSecondLatencyTicks, 0);

        double avgLatencyMs = accepted > 0
            ? (totalLatencyTicks / (double)accepted) * 1000.0 / Stopwatch.Frequency
            : 0.0;

        // 1. Запис нового значення у кільцевий буфер
        _rpsHistory[_head] = totalRps;
        _head = (_head + 1) % _options.WindowSize;
        if (_count < _options.WindowSize) _count++;

        // 2. Розрахунок МНК (P1(t) = a0 + a1 * t) та локальна екстраполяція
        double predictedRps = totalRps;
        double slope = 0.0;

        if (_count >= 3)
        {
            (predictedRps, slope) = ComputeOlsExtrapolation();
        }

        // 3. Оцінка завантаження ресурсів rho in [0, 1] на основі середньої затримки
        double rho = Math.Clamp(avgLatencyMs / _options.TargetLatencyMs, 0.0, 1.0);

        // 4. Адаптація ліміту
        double newLimit;
        if (slope > _options.MaxAllowedSlope)
        {
            // Аномально різкий сплеск (імітація флуду/атаки) — примусово обмежуємо ліміт
            newLimit = Math.Max(_options.MinLimit, _options.BaseLimit * (1.0 - 0.5 * rho));
        }
        else
        {
            // Плавна адаптація під легітимний тренд (наприклад, обідній пік)
            newLimit = _options.BaseLimit + _options.Alpha * (predictedRps - _options.BaseLimit) * (1.0 - rho);
        }

        int clampedLimit = (int)Math.Round(Math.Clamp(newLimit, _options.MinLimit, _options.MaxLimit));
        Volatile.Write(ref _currentLimit, clampedLimit);

        return new RateLimitSnapshot(
            DateTime.UtcNow, totalRps, predictedRps, slope, clampedLimit, accepted, rejected, avgLatencyMs);
    }

    private (double PredictedNext, double Slope) ComputeOlsExtrapolation()
    {
        int n = _count;
        int start = (_head - n + _options.WindowSize) % _options.WindowSize;

        double sumT = 0, sumTT = 0, sumY = 0, sumTY = 0;

        for (int i = 0; i < n; i++)
        {
            double t = i;
            double y = _rpsHistory[(start + i) % _options.WindowSize];

            sumT += t;
            sumTT += t * t;
            sumY += y;
            sumTY += t * y;
        }

        double denominator = n * sumTT - sumT * sumT;
        if (Math.Abs(denominator) < 1e-9)
        {
            return (sumY / n, 0.0);
        }

        double a1 = (n * sumTY - sumT * sumY) / denominator; // Швидкість зміни тренду (похідна)
        double a0 = (sumY - a1 * sumT) / n;

        // Локальна екстраполяція на наступний крок t = n
        double predictedNext = Math.Max(0.0, a0 + a1 * n);
        return (predictedNext, a1);
    }
}

public readonly record struct RateLimitSnapshot(
    DateTime TimestampUtc,
    int ActualRps,
    double PredictedRps,
    double Slope,
    int AdaptiveLimit,
    int Http200Count,
    int Http429Count,
    double AvgLatencyMs);