using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidosService.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; private set; }
        public required string Email { get; init; }
        public string PasswordHash { get; set; } = string.Empty;
    }
}
