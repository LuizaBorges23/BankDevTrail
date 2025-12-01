using BankDevTrail.DTOs;
using BankDevTrail.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace BankDevTrail.Controllers
{
    [ApiController]
    [Route("api/clients")]
    public class ClientsController : ControllerBase
    {
        private readonly IBankService _bank;

        public ClientsController(IBankService bank)
        {
            _bank = bank;
        }
        [AllowAnonymous] 
        [HttpPost]
        public IActionResult CreateClient([FromBody] CreateClientDto dto)
        {
            try
            {
                var client = _bank.CreateClient(dto.Nome, dto.Cpf, dto.DataNascimento, dto.Senha);
                return CreatedAtAction(nameof(GetClientAccounts), new { id = client.Id }, client);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpGet("{id}/accounts")]
        public IActionResult GetClientAccounts(Guid id)
        {
            try
            {
                var accounts = _bank.GetAccountsByClient(id);
                return Ok(accounts);
            }
            catch (Exception ex) { return NotFound(new { error = ex.Message }); }
        }
    }
}