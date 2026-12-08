using LoginCrudApp.Data;
using LoginCrudApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoginCrudApp.ViewComponents;

public class DailyEntryNotificationViewComponent : ViewComponent
{
    private readonly AppDbContext _context;

    public DailyEntryNotificationViewComponent(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var sessionUser = HttpContext.Session.GetString("LoggedInUser");
        if (string.IsNullOrWhiteSpace(sessionUser))
        {
            return Content(string.Empty);
        }

        var lastCheckedId = HttpContext.Session.GetInt32("LastCheckedDailyEntryId");
        if (lastCheckedId == null)
        {
            var currentMaxId = await _context.DailyEntries
                .AsNoTracking()
                .MaxAsync(e => (int?)e.Id) ?? 0;

            HttpContext.Session.SetInt32("LastCheckedDailyEntryId", currentMaxId);
            lastCheckedId = currentMaxId;
        }

        var unreadQuery = _context.DailyEntries
            .AsNoTracking()
            .Where(e => e.Id > lastCheckedId.Value)
            .OrderByDescending(e => e.Id);

        var unreadCount = await unreadQuery.CountAsync();
        var previewEntries = await unreadQuery.Take(8).ToListAsync();

        var vm = new DailyEntryNotificationViewModel
        {
            UnreadCount = unreadCount,
            UnreadEntries = previewEntries
        };

        return View(vm);
    }
}