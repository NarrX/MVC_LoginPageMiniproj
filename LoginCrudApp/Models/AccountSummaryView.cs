using System.ComponentModel.DataAnnotations.Schema;

namespace LoginCrudApp.Models
{
    public class AccountSummaryView
    {
        public int Id {get; set;}
        public string Username {get; set;} = string.Empty;
        public string Password {get; set;} = string.Empty;
        public int StoredNum {get; set;}
        public bool FirstCharCheck {get; set;}
    }
}