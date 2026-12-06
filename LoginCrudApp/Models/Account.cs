using System.ComponentModel.DataAnnotations;

namespace LoginCrudApp.Models

{
    public class Account
    {
        [Key]
        public int Id {get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        [RegularExpression(@"^[a-zA-Z0-9 ]+$", ErrorMessage = "Username can only contain letters, numbers, and spaces.")]
        public string Username {get; set; } = string.Empty;

        [Required]
        public string Password {get; set; } = string.Empty;

        public int StoredNum {get; set;} = -1;
    }
}