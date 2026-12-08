using LoginCrudApp.Data;
using LoginCrudApp.Models;

namespace LoginCrudApp.Services;

public class DailyRandomEntryService : BackgroundService
{
    private const string RandomChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    private static readonly TimeZoneInfo JakartaTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Asia/Jakarta");

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DailyRandomEntryService> _logger;

    public DailyRandomEntryService(
        IServiceScopeFactory scopeFactory,
        ILogger<DailyRandomEntryService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DailyRandomEntryService started.");

        var targetTime = new TimeSpan(16, 0, 0);

        var dailyTask = RunDailyAtTargetTimeAsync(targetTime, stoppingToken);
        var RepeatingTask = RunEveryIntervalAsync(TimeSpan.FromSeconds(180), stoppingToken);

        await Task.WhenAll(dailyTask, RepeatingTask);
    }

    private async Task RunDailyAtTargetTimeAsync(TimeSpan targetTime, CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var (nextRunWib, delay) = GetNextRunAndDelay(targetTime);
            _logger.LogInformation("Next daily DailyRandomEntryService run scheduled at {NextRun} WIB.", nextRunWib);

            await Task.Delay(delay, stoppingToken);
            await InsertRandomEntryAsync(stoppingToken);
        }
    }

    private async Task RunEveryIntervalAsync(TimeSpan interval, CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(interval);

        while (!stoppingToken.IsCancellationRequested &&
            await timer.WaitForNextTickAsync(stoppingToken))
        {
            await InsertRandomEntryAsync(stoppingToken);
        }
    }

    private static DateTime GetJakartaNow() =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, JakartaTimeZone);

    private static (DateTime NextRunWib, TimeSpan Delay) GetNextRunAndDelay(TimeSpan targetTime)
    {
        var nowWib = GetJakartaNow();
        var nextRunWib = nowWib.Date + targetTime;

        if (nextRunWib <= nowWib)
        {
            nextRunWib = nextRunWib.AddDays(1);
        }

        var delay = nextRunWib - nowWib;
        return (nextRunWib, delay > TimeSpan.Zero ? delay : TimeSpan.Zero);
    }

    private static string GenerateRandomString(int length = 8)
    {
        var buffer = new char[length];
        for (var i = 0; i < buffer.Length; i++)
        {
            buffer[i] = RandomChars[Random.Shared.Next(RandomChars.Length)];
        }

        return new string(buffer);
    }

    private async Task InsertRandomEntryAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var entry = new DailyEntry
            {
                Name = GenerateRandomString(8),
                Nominal = Random.Shared.Next(0, 10001),
                CreatedAt = GetJakartaNow()
            };

            dbContext.DailyEntries.Add(entry);
            await dbContext.SaveChangesAsync(stoppingToken);

            _logger.LogInformation(
                "Inserted DailyEntry Id={Id}, Name={Name}, Nominal={Nominal}",
                entry.Id,
                entry.Name,
                entry.Nominal);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal shutdown
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to insert daily random entry.");
        }
    }
}