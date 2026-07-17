using System.ComponentModel.DataAnnotations;

namespace Bibliotek.DTOs
{

    public class RegisterDto
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        [MinLength(6)]
        public string PassWord { get; set; }
      
        public bool IsEmailVerified { get; set; } = false;
        [Required]
        [StringLength(10)]
        public string Phone { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }

    }
}
