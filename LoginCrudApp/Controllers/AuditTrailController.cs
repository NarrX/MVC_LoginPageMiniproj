using LoginCrudApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoginCrudApp.Controllers;

public class AuditTrailController : Controller
{
    private readonly AppDbContext _context;

    public AuditTrailController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? table = null, string? search = null)
    {
        var query = _context.AuditTrails.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(table) && table != "All")
        {
            query = query.Where(x => x.AffectedTable == table);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.performedByName.Contains(term) ||
                x.Action.Contains(term) ||
                (x.Changes != null && x.Changes.Contains(term)));
        }

        var logs = await query
            .OrderByDescending(x => x.Timestamp)
            .ThenByDescending(x => x.Id)
            .Take(200)
            .ToListAsync();

        ViewBag.SelectedTable = table ?? "All";
        ViewBag.SearchTerm = search ?? string.Empty;

        return View(logs);
    }

    
}