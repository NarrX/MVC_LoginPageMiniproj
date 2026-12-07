using LoginCrudApp.Data;
using LoginCrudApp.Models;

namespace LoginCrudApp.Services;

public class DailyRandomEntryService : BackgroundService
{
    private const string RandomChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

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

        var targetTime = new TimeSpan(0, 41, 0);

        var now = DateTime.Now;
        var nextRun = now.Date + targetTime;
        if (nextRun <= now)
        {
            nextRun = nextRun.AddDays(1);
        }

        var initialDelay = nextRun - now;
        _logger.LogInformation("Next DailyRandomEntryService run scheduled at {NextRun}.", nextRun);

        await Task.Delay(initialDelay, stoppingToken);
        await InsertRandomEntryAsync(stoppingToken);

        using var timer = new PeriodicTimer(TimeSpan.FromHours(24));

        while (!stoppingToken.IsCancellationRequested &&
            await timer.WaitForNextTickAsync(stoppingToken))
        {
            await InsertRandomEntryAsync(stoppingToken);
        }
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
                Nominal = Random.Shared.Next(0, 10001)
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