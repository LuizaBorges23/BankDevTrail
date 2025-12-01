using System.ComponentModel.DataAnnotations;

namespace BankDevTrail.DTOs
{
    public class TransferDto
    {
        [Required]
        public string Remetente { get; set; } = null!;
        [Required]
        public string Destinatario { get; set; } = null!;
        [Range(0.01, double.MaxValue)]
        public decimal Valor { get; set; }
    }
}
