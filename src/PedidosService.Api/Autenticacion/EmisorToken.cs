using Microsoft.IdentityModel.Tokens;
using PedidosService.Application.Autenticacion;
using PedidosService.Domain.Entities;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace PedidosService.Api.Autenticacion
{
    public sealed class EmisorToken(SymmetricSecurityKey clave): IEmisorToken
    {
        public const string Emisor = "PedidosService.Api";
        public const string Audiencia = "PedidosService";
        public const int DuracionSegundos = 3600;

        public SesionDto Emitir(Usuario usuario)
        {
            var ahora = DateTime.UtcNow;

            var token = new JwtSecurityToken(
                issuer: Emisor,
                audience: Audiencia,
                claims: new[]
                {
                new Claim(JwtRegisteredClaimNames.Sub,
                    usuario.Id.ToString(CultureInfo.InvariantCulture)),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email)
                },
                notBefore: ahora,
                expires: ahora.AddSeconds(DuracionSegundos),
                signingCredentials: new SigningCredentials(
                    clave, SecurityAlgorithms.HmacSha256));

            var tokenSerializado = new JwtSecurityTokenHandler().WriteToken(token);
            return new SesionDto(tokenSerializado, DuracionSegundos);
        }
    }
}
