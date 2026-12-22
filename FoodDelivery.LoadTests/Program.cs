using System.Net;
using NBomber.Contracts.Stats;
using NBomber.CSharp;

// Вкажи актуальний URL та ендпоїнт твого проєкту FoodDelivery
const string targetUrl = "http://localhost:5194/api/restaurants";

using var httpClient = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(5)
};

var scenario = Scenario.Create("food_delivery_traffic_profile", async context =>
{
    try
    {
        using var response = await httpClient.GetAsync(targetUrl);
        var statusCode = ((int)response.StatusCode).ToString();

        if (response.IsSuccessStatusCode)
        {
            return Response.Ok(statusCode: statusCode);
        }

        // HTTP 429 та інші помилки фіксуються окремо за кодом статусу
        return Response.Fail(
            statusCode: statusCode,
            message: response.StatusCode == HttpStatusCode.TooManyRequests
                ? "Rate Limited (429)"
                : response.ReasonPhrase ?? "HTTP Error");
    }
    catch (Exception ex)
    {
        return Response.Fail(message: ex.Message);
    }
})
.WithoutWarmUp()
.WithLoadSimulations(
    // 1. Базовий спокійний трафік: 30 RPS протягом 15 с
    Simulation.Inject(rate: 30, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(15)),

    // 2. Плавний обідній пік: ріст до 110 RPS за 30 с -> утримання 20 с -> спад до 40 RPS за 15 с
    Simulation.RampingInject(rate: 110, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(30)),
    Simulation.Inject(rate: 110, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(20)),
    Simulation.RampingInject(rate: 40, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(15)),

    // 3. Різкий імпульсний сплеск (імітація флуду/атаки): 220 RPS протягом 15 с
    Simulation.Inject(rate: 220, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(15)),

    // 4. Відновлення нормальної роботи: 35 RPS протягом 20 с
    Simulation.Inject(rate: 35, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(20))
);

NBomberRunner
    .RegisterScenarios(scenario)
    .WithReportFolder("reports")
    .WithReportFormats(ReportFormat.Html, ReportFormat.Csv, ReportFormat.Md)
    .Run();