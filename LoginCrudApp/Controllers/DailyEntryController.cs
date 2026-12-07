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
}