using System.ComponentModel.DataAnnotations;

namespace BankDevTrail.DTOs
{
    public class UserDto
    {
        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        public string Role { get; set; } = "Client";
    }
}
