using System;
using System.ComponentModel.DataAnnotations;

namespace BankDevTrail.DTOs
{
    public class OperationDto
    {
        [Required]
        public string NumeroConta { get; set; } = null!;
        [Range(0.01, double.MaxValue)]
        public decimal Valor { get; set; }
    }
}
