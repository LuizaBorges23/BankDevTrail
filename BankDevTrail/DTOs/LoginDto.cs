using System.ComponentModel.DataAnnotations;

namespace BankDevTrail.DTOs
{
    public class Login
    {
        [Required]
        public string Cpf { get; set; } = null!;

        [Required]
        public string Senha { get; set; } = null!;
    }
}
