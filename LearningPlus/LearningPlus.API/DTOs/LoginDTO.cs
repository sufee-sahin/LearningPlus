using System.ComponentModel.DataAnnotations;

namespace LearningPlus.API.DTOs
{
    public class LoginDTO
    {
        [Required]
        public string EmailOrMobile { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
