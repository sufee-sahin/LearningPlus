using System.ComponentModel.DataAnnotations;

namespace LearningPlus.API.DTOs
{
    public class RegistrationDTO
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;
        [Required]

        [StringLength(50)]
        public string LastName { get; set; } =string.Empty;
        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;
        [Required]
        [StringLength(15),MinLength(10)]
        public string MobileNo { get; set; } = string.Empty;
        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = string.Empty;
        [Required]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
