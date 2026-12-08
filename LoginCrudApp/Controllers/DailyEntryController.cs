using LoginCrudApp.Data;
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

        } catch {
            TempData["CrudStatus"] = "error";
            TempData["CrudMessage"] = "Failed to delete entries";
        }

        return RedirectToAction(nameof(Index));
    }
}