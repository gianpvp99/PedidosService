using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Storage;
using Polly;
using Polly.CircuitBreaker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosService.Infrastructure.Persistencia
{
    public sealed class CircuitoSql
    {
        private readonly ResiliencePipeline _pipeline = new ResiliencePipelineBuilder()
        .AddCircuitBreaker(new CircuitBreakerStrategyOptions
        {
            FailureRatio = 0.5,
            MinimumThroughput = 4,
            SamplingDuration = TimeSpan.FromSeconds(60),
            BreakDuration = TimeSpan.FromSeconds(15),
            ShouldHandle = args => ValueTask.FromResult(
                EsFalloDeDisponibilidad(args.Outcome.Exception))
        })
        .Build();

        public Task<T> EjecutarAsync<T>(
            Func<CancellationToken, Task<T>> operacion,
            CancellationToken cancellationToken)
        {
            return _pipeline.ExecuteAsync(
                ct => new ValueTask<T>(operacion(ct)),
                cancellationToken).AsTask();
        }

        public static bool EsFalloDeDisponibilidad(Exception? error)
        {
            for (var causa = error; causa is not null; causa = causa.InnerException)
            {
                if (causa is RetryLimitExceededException)
                    return true;

                if (causa is SqlException sql &&
                    (sql.IsTransient || sql.Number is -2 or 53 or 10053 or 10054 or 10060))
                    return true;
            }

            return false;
        }
    }
}
