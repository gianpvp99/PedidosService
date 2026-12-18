using System.ComponentModel.DataAnnotations;

namespace PedidosService.Api.Contratos
{
    public class CrearPedidoReq
    {
        [Required, MaxLength(50)]
        public required string NumeroPedido { get; init; }

        [Required, MaxLength(150)]
        public required string Cliente { get; init; }

        public required DateOnly Fecha { get; init; }

        [Range(typeof(decimal), "0.01", "99999999.99",
            ParseLimitsInInvariantCulture = true)]
        public required decimal Total { get; init; }
    }
}
