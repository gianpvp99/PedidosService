namespace PedidosService.Domain.Entities
{
    public class Pedido
    {

        public int Id { get; private set; }
        public string NumeroPedido { get; private set; }
        public string Cliente { get; private set; }
        public DateOnly Fecha { get; private set; } // DateOnly porque solo necesitamos la fecha, no la hora
        public decimal Total { get; private set; }
        public string Estado { get; private set; }
        public bool Eliminado { get; private set; }
        public Pedido(string numeroPedido, string cliente, DateOnly fecha, decimal total)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(numeroPedido);
            ArgumentException.ThrowIfNullOrWhiteSpace(cliente);

            NumeroPedido = numeroPedido.Trim();
            Cliente = cliente.Trim();
            Fecha = fecha;
            Estado = "Registrado";
            ActualizarTotal(total);
        }

        public void ActualizarTotal(decimal total)
        {
            if (total <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(total), "El total del pedido debe ser mayor que cero.");
            }

            Total = total;
        }

        public void Actualizar(string numeroPedido, string cliente, DateOnly fecha, decimal total, string estado)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(numeroPedido);
            ArgumentException.ThrowIfNullOrWhiteSpace(cliente);
            ArgumentException.ThrowIfNullOrWhiteSpace(estado);

            ActualizarTotal(total);
            NumeroPedido = numeroPedido.Trim();
            Cliente = cliente.Trim();
            Fecha = fecha;
            Estado = estado.Trim();
        }

    }

}
