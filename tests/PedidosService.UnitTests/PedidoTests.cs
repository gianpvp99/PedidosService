using PedidosService.Domain.Entities;

namespace PedidosService.UnitTests;

public class PedidoTests
{
    [Fact]
    public void CrearPedido_ConTotalPositivo_GuardaElTotal()
    {
        var pedido = new Pedido("PED-001", "Piero", new DateOnly(2026, 1, 10), 250.75m);

        Assert.Equal(250.75m, pedido.Total);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CrearPedido_ConTotalCeroONegativo_LanzaExcepcion(int total)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Pedido("PED-001", "Piero", new DateOnly(2026, 1, 10), total));
    }

    [Fact]
    public void ActualizarTotal_ConCero_ConservaElTotalAnterior()
    {
        var pedido = new Pedido("PED-001", "Piero", new DateOnly(2026, 1, 10), 100m);

        Assert.Throws<ArgumentOutOfRangeException>(() => pedido.ActualizarTotal(0));

        Assert.Equal(100m, pedido.Total);
    }
}