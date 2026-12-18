using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosService.Api.Contratos;
using PedidosService.Application.Pedidos;

namespace PedidosService.Api.Controllers
{
  
    [ApiController]
    [Authorize]
    [Route("api/pedidos")]
    public class PedidosController(CrearPedido crearPedido) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Crear(
            CrearPedidoReq request,
            CancellationToken cancellationToken)
        {
            if (decimal.Round(request.Total, 2) != request.Total)
            {
                ModelState.AddModelError(nameof(request.Total),
                    "El total admite hasta dos decimales.");
                return ValidationProblem(ModelState);
            }

            try
            {
                var id = await crearPedido.EjecutarAsync(
                    request.NumeroPedido,
                    request.Cliente,
                    request.Fecha,
                    request.Total,
                    cancellationToken);

                return Created($"/api/pedidos/{id}", new { id });
            }
            catch (NumeroPedidoDuplicadoException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Número de pedido duplicado",
                    detail: ex.Message);
            }
        }

    }
}