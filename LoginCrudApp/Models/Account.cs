using System.ComponentModel.DataAnnotations;

namespace LoginCrudApp.Models

{
    public class Account
    {
        [Key]
        public int Id {get; set; }

        [Required]
        public string Username {get; set; } = string.Empty;

        [Required]
        public string Password {get; set; } = string.Empty;

        public int StoredNum {get; set;} = -1;
    }
}