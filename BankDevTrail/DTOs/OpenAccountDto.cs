using BankDevTrail.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace BankDevTrail.DTOs
{
    public class OpenAccountDto
    {
        [Required]
        public Guid ClienteId { get; set; }
        [Required]
        public AccountType Tipo { get; set; }
        [Required]
        public string Numero { get; set; } = null!;
    }
}
