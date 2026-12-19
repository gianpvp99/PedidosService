using System.ComponentModel.DataAnnotations;

namespace PedidosService.Api.Contratos
{
    public class LoginReq
    {
        [Required, EmailAddress, MaxLength(254)]
        public required string Email { get; init; }

        [Required]
        public required string Password { get; init; }
    }
}
