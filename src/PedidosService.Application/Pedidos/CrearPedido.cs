using PedidosService.Domain.Entities;

namespace PedidosService.Application.Pedidos
{
    public class CrearPedido(IPedidoRepository repositorio)
    {
        public async Task<int> EjecutarAsync(
            string numeroPedido,
            string cliente,
            DateOnly fecha,
            decimal total,
            CancellationToken cancellationToken)
        {
            var pedido = new Pedido(numeroPedido, cliente, fecha, total);

            await repositorio.AgregarAsync(pedido, cancellationToken);

            return pedido.Id;
        }
    }
}
