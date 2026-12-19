using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using PedidosService.Api.Autenticacion;
using PedidosService.Api.Contratos;
using PedidosService.Application.Autenticacion;
using PedidosService.Domain.Entities;
using PedidosService.Infrastructure.Persistencia;

namespace PedidosService.Api.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController(IniciarSesion iniciarSesion) : ControllerBase {

        [AllowAnonymous]
        [HttpPost("login")]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(LoginReq request, CancellationToken cancellationToken)
        {
            var sesion = await iniciarSesion.EjecutarAsync(
            request.Email, request.Password, cancellationToken);

            if (sesion is null)
            {
                return Unauthorized(new { mensaje = "Credenciales inválidas." });
            }

            return Ok(sesion);
        }
    }
}
