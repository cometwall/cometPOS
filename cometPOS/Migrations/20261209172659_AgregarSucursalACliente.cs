using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cometPOS.Migrations
{
    /// <inheritdoc />
    public partial class AgregarSucursalACliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SucursalId",
                table: "Clientes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_SucursalId",
                table: "Clientes",
                column: "SucursalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_Sucursales_SucursalId",
                table: "Clientes",
                column: "SucursalId",
                principalTable: "Sucursales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_Sucursales_SucursalId",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_SucursalId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "SucursalId",
                table: "Clientes");
        }
    }
}
