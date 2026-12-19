using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PedidosService.Application.Autenticacion;
using PedidosService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosService.Infrastructure.Persistencia
{
    public sealed class ValidadorCredenciales(
        PedidosDbContext db,
        IPasswordHasher<Usuario> hasher,
        CircuitoSql circuito) : IValidadorCredenciales
    {
        public async Task<Usuario?> ValidarAsync(
        string email, string password, CancellationToken cancellationToken)
        {
            var usuario = await circuito.EjecutarAsync(
                ct => db.Usuarios.SingleOrDefaultAsync(u => u.Email == email, ct),
                cancellationToken);

            if (usuario is null)
            {
                return null;
            }

            var resultado = hasher.VerifyHashedPassword(
                usuario, usuario.PasswordHash, password);

            if (resultado == PasswordVerificationResult.Failed)
            {
                return null;
            }

            if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.PasswordHash = hasher.HashPassword(usuario, password);

                await circuito.EjecutarAsync(
                    ct => db.SaveChangesAsync(ct),
                    cancellationToken);
            }

            return usuario;
        }
    }
}
