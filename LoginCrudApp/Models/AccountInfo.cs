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

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Phone number can only contain numbers.")]
        public string PhoneNum {get;set;} = string.Empty;        

    }
}
