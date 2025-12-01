using BankDevTrail.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BankDevTrail.Services
{
    public class TokenService
    {
        private const string SECRET_KEY = "BankDevTrail_2025@_Servicos_Transferencias";
        public string GenerateToken(Client client)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(SECRET_KEY);

            var tokenDescriptor = new SecurityTokenDescriptor
            {

                Subject = new ClaimsIdentity(new[]
                {

                    new Claim(ClaimTypes.Name, client.Cpf),


                    new Claim(ClaimTypes.Role, "Client"),


                    new Claim("id", client.Id.ToString()),


                    new Claim("nome", client.Nome)
                }),

                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}