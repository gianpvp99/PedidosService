using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedidosService.Api.Contratos;
using PedidosService.Application.Pedidos;

namespace PedidosService.Api.Controllers
{
  
    [ApiController]
    [Authorize]
    [Route("api/pedidos")]
    public class PedidosController(CrearPedido crearPedido, IPedidoRepository repositorio, ActualizarPedido actualizarPedido) : ControllerBase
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

                return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id });
            }
            catch (NumeroPedidoDuplicadoException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Número de pedido duplicado",
                    detail: ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<PedidoDto>>> Listar(CancellationToken cancellationToken)
        {
            var pedidos = await repositorio.ListarAsync(cancellationToken);
            return Ok(pedidos);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PedidoDto>> ObtenerPorId(int id, CancellationToken cancellationToken)
        {
            var pedido = await repositorio.ObtenerPorIdAsync(id, cancellationToken);

            if (pedido is null)
            {
                return NotFound();
            }

            return Ok(pedido);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(int id, ActualizarPedidoReq request, CancellationToken cancellationToken)
        {
            try
            {
                var actualizado = await actualizarPedido.EjecutarAsync(
                    id, request.NumeroPedido, request.Cliente, request.Fecha,
                    request.Total, request.Estado, cancellationToken);

                if (!actualizado)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (NumeroPedidoDuplicadoException ex)
            {
                return Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Número de pedido duplicado",
                    detail: ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
        {
            var eliminado = await repositorio.EliminarAsync(id, cancellationToken);

            if (!eliminado)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}