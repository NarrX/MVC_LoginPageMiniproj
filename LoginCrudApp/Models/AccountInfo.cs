using System.ComponentModel.DataAnnotations;

namespace LoginCrudApp.Models
{
    public class AccountInfo
    {
        public int Id {get; set;}

        public int AccountId {get;set;}
        public Account AccountObj {get;set;} = null!;

        [Required]
        public string EntryName {get;set;} = "Main";

        [Required]
        public string Address {get;set;} = string.Empty;

        [Required]
        public string PhoneNum {get;set;} = string.Empty;        

    }
}
