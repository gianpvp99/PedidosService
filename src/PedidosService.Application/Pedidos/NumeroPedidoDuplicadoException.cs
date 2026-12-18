using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosService.Application.Pedidos
{
    public sealed class NumeroPedidoDuplicadoException(string numeroPedido, Exception causa) 
        : Exception($"Ya existe un pedido con el número '{numeroPedido}'.", causa) {}
}
