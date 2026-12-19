using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PedidosService.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class AgregarEliminacionLogicaPedidos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Eliminado",
                table: "Pedidos",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Eliminado",
                table: "Pedidos");
        }
    }
}
