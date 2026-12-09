using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace cometPOS.Migrations
{
    /// <inheritdoc />
    public partial class CrearTablaMovimientoCuentaCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MovimientoCuentaClientes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<string>(type: "text", nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    MetodoPago = table.Column<string>(type: "text", nullable: true),
                    ReferenciaTipo = table.Column<string>(type: "text", nullable: true),
                    ReferenciaId = table.Column<long>(type: "bigint", nullable: true),
                    UsuarioId = table.Column<int>(type: "integer", nullable: true),
                    Notas = table.Column<string>(type: "text", nullable: true),
                    FechaMovimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientoCuentaClientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovimientoCuentaClientes_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientoCuentaClientes_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoCuentaClientes_ClienteId",
                table: "MovimientoCuentaClientes",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoCuentaClientes_FechaMovimiento",
                table: "MovimientoCuentaClientes",
                column: "FechaMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoCuentaClientes_ReferenciaTipo_ReferenciaId",
                table: "MovimientoCuentaClientes",
                columns: new[] { "ReferenciaTipo", "ReferenciaId" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoCuentaClientes_UsuarioId",
                table: "MovimientoCuentaClientes",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovimientoCuentaClientes");
        }
    }
}
