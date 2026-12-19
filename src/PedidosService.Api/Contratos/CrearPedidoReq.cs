using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace PedidosService.Api.Contratos
{
    public abstract class DatosPedidoReq: IValidatableObject
    {
        [Required, MaxLength(50)]
        public required string NumeroPedido { get; init; }

        [Required, MaxLength(150)]
        public required string Cliente { get; init; }

        public required DateOnly Fecha { get; init; }

        [Range(typeof(decimal), "0.01", "99999999.99",
            ParseLimitsInInvariantCulture = true)]
        public required decimal Total { get; init; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (decimal.Round(Total, 2) != Total)
            {
                yield return new ValidationResult(
                    "El total admite hasta dos decimales.",
                    new[] { nameof(Total) });
            }
        }
    }
    public class CrearPedidoReq : DatosPedidoReq
    {
    }

    public class ActualizarPedidoReq : DatosPedidoReq
    {
        [Required, MaxLength(50)]
        public required string Estado { get; init; }
    }
}
