namespace LoginCrudApp.Models
{
    public class AccountInfoView
    {
        public int Id { get; set; }
        public int? AccountId { get; set; }
        public string? Username { get; set; }
        public string EntryName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNum { get; set; } = string.Empty;
    }
}