using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PedidosService.Application.Pedidos;
using PedidosService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosService.Infrastructure.Persistencia
{
    public class PedidoRepository(PedidosDbContext db) : IPedidoRepository
    {
        public async Task AgregarAsync(
            Pedido pedido,
            CancellationToken cancellationToken)
        {
            db.Pedidos.Add(pedido);

            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is SqlException sql &&
                sql.Number == 2601 &&
                sql.Message.Contains("'IX_Pedidos_NumeroPedido'", StringComparison.Ordinal))
            {
                throw new NumeroPedidoDuplicadoException(pedido.NumeroPedido, ex);
            }
        }
    }
}
