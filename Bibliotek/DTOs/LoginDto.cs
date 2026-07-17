using System.ComponentModel.DataAnnotations;

namespace Bibliotek.DTOs
{
    public class LoginDto
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        [MinLength(6)]
        public string PassWord { get; set; }
     

    }
}
