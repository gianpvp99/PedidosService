using System.Linq.Expressions;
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
    public class PedidoRepository(PedidosDbContext db, CircuitoSql circuito) : IPedidoRepository
    {
        public async Task AgregarAsync(
            Pedido pedido,
            CancellationToken cancellationToken)
        {
            db.Pedidos.Add(pedido);
            await GuardarAsync(pedido, cancellationToken);
        }

        public Task<Pedido?> BuscarParaEditarAsync(int id, CancellationToken cancellationToken)
        {
            return circuito.EjecutarAsync(
                    ct => db.Pedidos.SingleOrDefaultAsync(p => p.Id == id, ct),
                    cancellationToken);
        }

        public async Task GuardarAsync(Pedido pedido, CancellationToken cancellationToken)
        {
            try
            {
                await circuito.EjecutarAsync(ct => db.SaveChangesAsync(ct), cancellationToken);
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is SqlException sql &&
                sql.Number == 2601 &&
                sql.Message.Contains("'IX_Pedidos_NumeroPedido'", StringComparison.Ordinal))
            {
                throw new NumeroPedidoDuplicadoException(pedido.NumeroPedido, ex);
            }
        }

        private static readonly Expression<Func<Pedido, PedidoDto>> 
            ProyectarPedido = pedido => new PedidoDto(
            pedido.Id,
            pedido.NumeroPedido,
            pedido.Cliente,
            pedido.Fecha,
            pedido.Total,
            pedido.Estado
        );
        public async Task<IReadOnlyList<PedidoDto>> ListarAsync(CancellationToken cancellationToken)
        {
            return await circuito.EjecutarAsync(
                ct => db.Pedidos
                    .OrderByDescending(p => p.Fecha)
                    .ThenByDescending(p => p.Id)
                    .Select(ProyectarPedido)
                    .ToListAsync(ct),
                cancellationToken);
        }

        public Task<PedidoDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
        {
            return circuito.EjecutarAsync(
                ct => db.Pedidos
                    .Where(p => p.Id == id)
                    .Select(ProyectarPedido)
                    .SingleOrDefaultAsync(ct),
                cancellationToken);
        }

        public async Task<bool> EliminarAsync(int id, CancellationToken cancellationToken)
        {
            var filasActualizadas = await circuito.EjecutarAsync(
                ct => db.Pedidos
                    .Where(p => p.Id == id)
                    .ExecuteUpdateAsync(
                        cambios => cambios.SetProperty(p => p.Eliminado, true),
                        ct),
                cancellationToken);

            return filasActualizadas == 1;
        }
    }
}
