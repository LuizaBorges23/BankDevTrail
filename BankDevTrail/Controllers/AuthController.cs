using BankDevTrail.DTOs;
using BankDevTrail.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BankDevTrail.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IBankService _bankService;

        public AuthController(IBankService bankService)
        {
            _bankService = bankService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] Login dto)
        {
            try
            {
                var token = _bankService.Login(dto.Cpf, dto.Senha);
                return Ok(new { token = token });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { error = "Usuário ou senha inválidos" });
            }
        }
    }
}