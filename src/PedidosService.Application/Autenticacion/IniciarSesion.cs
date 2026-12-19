using PedidosService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosService.Application.Autenticacion
{
    public sealed record SesionDto(string Token, int ExpiresIn);

    public interface IValidadorCredenciales
    {
        Task<Usuario?> ValidarAsync(string email, string password, CancellationToken cancellationToken);
    }

    public interface IEmisorToken
    {
        SesionDto Emitir(Usuario usuario);
    }
    public sealed class IniciarSesion(
        IValidadorCredenciales credenciales,
        IEmisorToken emisor
    )
    {
        public async Task<SesionDto?> EjecutarAsync(string email, string password, CancellationToken cancellationToken)
        {
            var emailNormalizado = email.Trim().ToLowerInvariant();

            var usuario = await credenciales.ValidarAsync(emailNormalizado, password, cancellationToken);

            if (usuario is null)
            {
                return null;
            }

            return emisor.Emitir(usuario);
        }
    }
}
