namespace LoginCrudApp.Models;

public class DailyEntryByDateViewModel
{
    public DateOnly SelectedDate { get; set; }
    public List<DailyEntry> Entries { get; set; } = new();
    public int EntryCount { get; set; }
    public int NominalSum { get; set; }
}