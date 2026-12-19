using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosService.Application.Pedidos
{
    public sealed record PedidoDto(
        int Id,
        string NumeroPedido,
        string Cliente,
        DateOnly Fecha,
        decimal Total,
        string Estado
    );
}
