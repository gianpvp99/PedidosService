using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;
using PedidosService.Infrastructure.Persistencia;
using Polly.CircuitBreaker;
using Xunit;

namespace PedidosService.UnitTests
{
    public class CircuitoSqlTests
    {
        [Fact]
        public async Task DespuesDeCuatroFallos_RechazaLaQuintaOperacion()
        {
            var circuito = new CircuitoSql();
            var ejecuciones = 0;

            Task<int> Fallar(CancellationToken ct)
            {
                ejecuciones++;
                throw new RetryLimitExceededException("Fallo simulado para la prueba.");
            }

            for (var i = 0; i < 4; i++)
            {
                await Assert.ThrowsAsync<RetryLimitExceededException>(
                    () => circuito.EjecutarAsync(Fallar, CancellationToken.None));
            }

            await Assert.ThrowsAnyAsync<BrokenCircuitException>(
                () => circuito.EjecutarAsync(Fallar, CancellationToken.None));

            Assert.Equal(4, ejecuciones);
        }
    }
}
