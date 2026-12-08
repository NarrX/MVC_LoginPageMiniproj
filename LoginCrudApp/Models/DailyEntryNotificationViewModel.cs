namespace LoginCrudApp.Models;

public class DailyEntryNotificationViewModel
{
    public int UnreadCount { get; set; }
    public List<DailyEntry> UnreadEntries { get; set; } = new();
}