namespace FoodDelivery.Api.RateLimiting;

public sealed class AdaptiveRateLimitOptions
{
    public int WindowSize { get; set; } = 10;          // Глибина вікна N (секунд)
    public int BaseLimit { get; set; } = 50;           // Базовий ліміт (RPS)
    public int MinLimit { get; set; } = 20;            // Мінімальний ліміт (RPS)
    public int MaxLimit { get; set; } = 150;           // Максимальна ємність сервера (RPS)
    public double Alpha { get; set; } = 0.7;           // Коефіцієнт чутливості адаптації (0..1)
    public double MaxAllowedSlope { get; set; } = 25.0;// Поріг похідної a1 для виявлення DDoS/флуду
    public double TargetLatencyMs { get; set; } = 150; // Цільова затримка для оцінки навантаження (rho)
    public string? MetricsCsvPath { get; set; } = "rate_limit_metrics.csv"; // Лог для графіків у тези
}
