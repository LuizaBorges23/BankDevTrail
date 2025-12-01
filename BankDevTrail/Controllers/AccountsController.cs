using BankDevTrail.DTOs;
using BankDevTrail.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace BankDevTrail.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    public class AccountsController : ControllerBase
    {
        private readonly IBankService _bank;

        public AccountsController(IBankService bank) => _bank = bank;

        [HttpPost("open")]
        public IActionResult OpenAccount([FromBody] OpenAccountDto dto)
        {
            try
            {
                var idLogado = User.FindFirst("id")?.Value;
                if (string.IsNullOrEmpty(idLogado))
                {
                    return Unauthorized(new { error = "Você precisa estar logado para abrir uma conta." });
                }
                Guid clienteId = Guid.Parse(idLogado);
                var acc = _bank.OpenAccount(dto.Numero, dto.ClienteId, dto.Tipo);
                return CreatedAtAction(nameof(GetAccount), new { numero = acc.Numero }, acc);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpGet("{numero}")]
        [Authorize(Roles = "Client")]
        public IActionResult GetAccount(string numero)
        {
            var acc = _bank.GetAccount(numero);
            if (acc == null) return NotFound();
            return Ok(acc);
        }

        [HttpPost("deposit")]
        public IActionResult Deposit([FromBody] OperationDto dto)
        {
            try
            {
                _bank.Deposit(dto.NumeroConta, dto.Valor);
                return Ok(new { message = "Depósito realizado." });
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpPost("withdraw")]
        public IActionResult Withdraw([FromBody] OperationDto dto)
        {
            try
            {
                _bank.Withdraw(dto.NumeroConta, dto.Valor);
                return Ok(new { message = "Saque realizado." });
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpPost("transfer")]
        public IActionResult Transfer([FromBody] TransferDto dto)
        {
            try
            {
                _bank.Transfer(dto.Remetente, dto.Destinatario, dto.Valor, aplicarTaxa: true);
                return Ok(new { message = "Transferência realizada." });
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpGet("{numero}/statement")]
        public IActionResult Statement(string numero)
        {
            try
            {
                var extrato = _bank.GetAccountStatement(numero);
                return Ok(extrato);
            }
            catch (Exception ex) { return NotFound(new { error = ex.Message }); }
        }
    }
}
