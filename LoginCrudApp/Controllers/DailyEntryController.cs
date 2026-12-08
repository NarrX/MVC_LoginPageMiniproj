using LoginCrudApp.Data;
using LoginCrudApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoginCrudApp.Controllers;

public class DailyEntryController : Controller
{
    private readonly AppDbContext _context;

    public DailyEntryController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var entries = await _context.DailyEntries
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .ToListAsync();

        var latestId = entries.FirstOrDefault()?.Id
            ?? await _context.DailyEntries.AsNoTracking().MaxAsync(e => (int?)e.Id)
            ?? 0;

        HttpContext.Session.SetInt32("LastCheckedDailyEntryId", latestId);

        return View(entries);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAll(CancellationToken cancellationToken)
    {
        try
        {
            var deletedCount = await _context.DailyEntries.ExecuteDeleteAsync(cancellationToken);
            TempData["CrudStatus"] = "success";
            TempData["CrudMessage"] = $"Successfully deleted {deletedCount} entries";
        }
        catch
        {
            TempData["CrudStatus"] = "error";
            TempData["CrudMessage"] = "Failed to delete entries";
        }

        return RedirectToAction(nameof(Index));
    }


    public async Task<IActionResult> ByDate(DateOnly? date, CancellationToken cancellationToken)
    {
        var selectedDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));

        var startOfDay = selectedDate.ToDateTime(TimeOnly.MinValue);
        var endOfDay = selectedDate.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var entries = await _context.DailyEntries
            .AsNoTracking()
            .Where(x => x.CreatedAt >= startOfDay && x.CreatedAt < endOfDay)
            .OrderByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

        var vm = new DailyEntryByDateViewModel
        {
            SelectedDate = selectedDate,
            Entries = entries,
            EntryCount = entries.Count,
            NominalSum = entries.Sum(x => x.Nominal)
        };

        return View(vm);
    }
}