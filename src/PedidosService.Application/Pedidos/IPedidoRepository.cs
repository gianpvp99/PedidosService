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
    }
}
