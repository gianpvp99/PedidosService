using PedidosService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosService.Application.Pedidos
{
    public interface IPedidoRepository
    {
        Task AgregarAsync(Pedido pedido, CancellationToken cancellationToken);
        Task<IReadOnlyList<PedidoDto>> ListarAsync(CancellationToken cancellationToken);
        Task<PedidoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
        Task<Pedido?> BuscarParaEditarAsync(int id, CancellationToken cancellationToken);
        Task GuardarAsync(Pedido pedido, CancellationToken cancellationToken);
        Task<bool> EliminarAsync(int id, CancellationToken cancellationToken);
    }
}
