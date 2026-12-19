using PedidosService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosService.Application.Pedidos
{
    public class ActualizarPedido(IPedidoRepository repositorio)
    {
        public async Task<bool> EjecutarAsync(
        int id, string numeroPedido, string cliente, DateOnly fecha,
        decimal total, string estado, CancellationToken cancellationToken)
        {
            Pedido? pedido = await repositorio.BuscarParaEditarAsync(id, cancellationToken);

            if (pedido is null)
            {
                return false;
            }

            pedido.Actualizar(numeroPedido, cliente, fecha, total, estado);
            await repositorio.GuardarAsync(pedido, cancellationToken);
            return true;
        }
    }
}
