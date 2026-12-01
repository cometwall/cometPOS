using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cometPOS.Migrations
{
    /// <inheritdoc />
    public partial class IndicesRelaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UnidadesMedida_EmpresaId",
                table: "UnidadesMedida");

            migrationBuilder.DropIndex(
                name: "IX_Retornables_EmpresaId",
                table: "Retornables");

            migrationBuilder.DropIndex(
                name: "IX_ProductoVariantes_EmpresaId",
                table: "ProductoVariantes");

            migrationBuilder.DropIndex(
                name: "IX_ProductoVariantes_Sku",
                table: "ProductoVariantes");

            migrationBuilder.DropIndex(
                name: "IX_ProductoSeries_NumeroSerie",
                table: "ProductoSeries");

            migrationBuilder.DropIndex(
                name: "IX_ProductoSeries_VarianteId",
                table: "ProductoSeries");

            migrationBuilder.DropIndex(
                name: "IX_ProductoLotes_VarianteId",
                table: "ProductoLotes");

            migrationBuilder.DropIndex(
                name: "IX_Marcas_EmpresaId",
                table: "Marcas");

            migrationBuilder.DropIndex(
                name: "IX_IdentificadoresProducto_Codigo",
                table: "IdentificadoresProducto");

            migrationBuilder.DropIndex(
                name: "IX_IdentificadoresProducto_EmpresaId",
                table: "IdentificadoresProducto");

            migrationBuilder.DropIndex(
                name: "IX_Categorias_EmpresaId",
                table: "Categorias");

            migrationBuilder.DropIndex(
                name: "IX_AtributoValores_AtributoId",
                table: "AtributoValores");

            migrationBuilder.DropIndex(
                name: "IX_Atributos_EmpresaId",
                table: "Atributos");

            migrationBuilder.CreateIndex(
                name: "IX_UnidadesMedida_EmpresaId_Abreviatura",
                table: "UnidadesMedida",
                columns: new[] { "EmpresaId", "Abreviatura" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Retornables_EmpresaId_Codigo",
                table: "Retornables",
                columns: new[] { "EmpresaId", "Codigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductoVariantes_EmpresaId_Sku",
                table: "ProductoVariantes",
                columns: new[] { "EmpresaId", "Sku" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductoSeries_VarianteId_NumeroSerie",
                table: "ProductoSeries",
                columns: new[] { "VarianteId", "NumeroSerie" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductoLotes_VarianteId_NumeroLote",
                table: "ProductoLotes",
                columns: new[] { "VarianteId", "NumeroLote" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Marcas_EmpresaId_Nombre",
                table: "Marcas",
                columns: new[] { "EmpresaId", "Nombre" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IdentificadoresProducto_EmpresaId_Codigo",
                table: "IdentificadoresProducto",
                columns: new[] { "EmpresaId", "Codigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_EmpresaId_Nombre",
                table: "Categorias",
                columns: new[] { "EmpresaId", "Nombre" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AtributoValores_AtributoId_Valor",
                table: "AtributoValores",
                columns: new[] { "AtributoId", "Valor" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Atributos_EmpresaId_Nombre",
                table: "Atributos",
                columns: new[] { "EmpresaId", "Nombre" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UnidadesMedida_EmpresaId_Abreviatura",
                table: "UnidadesMedida");

            migrationBuilder.DropIndex(
                name: "IX_Retornables_EmpresaId_Codigo",
                table: "Retornables");

            migrationBuilder.DropIndex(
                name: "IX_ProductoVariantes_EmpresaId_Sku",
                table: "ProductoVariantes");

            migrationBuilder.DropIndex(
                name: "IX_ProductoSeries_VarianteId_NumeroSerie",
                table: "ProductoSeries");

            migrationBuilder.DropIndex(
                name: "IX_ProductoLotes_VarianteId_NumeroLote",
                table: "ProductoLotes");

            migrationBuilder.DropIndex(
                name: "IX_Marcas_EmpresaId_Nombre",
                table: "Marcas");

            migrationBuilder.DropIndex(
                name: "IX_IdentificadoresProducto_EmpresaId_Codigo",
                table: "IdentificadoresProducto");

            migrationBuilder.DropIndex(
                name: "IX_Categorias_EmpresaId_Nombre",
                table: "Categorias");

            migrationBuilder.DropIndex(
                name: "IX_AtributoValores_AtributoId_Valor",
                table: "AtributoValores");

            migrationBuilder.DropIndex(
                name: "IX_Atributos_EmpresaId_Nombre",
                table: "Atributos");

            migrationBuilder.CreateIndex(
                name: "IX_UnidadesMedida_EmpresaId",
                table: "UnidadesMedida",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Retornables_EmpresaId",
                table: "Retornables",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoVariantes_EmpresaId",
                table: "ProductoVariantes",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoVariantes_Sku",
                table: "ProductoVariantes",
                column: "Sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductoSeries_NumeroSerie",
                table: "ProductoSeries",
                column: "NumeroSerie");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoSeries_VarianteId",
                table: "ProductoSeries",
                column: "VarianteId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoLotes_VarianteId",
                table: "ProductoLotes",
                column: "VarianteId");

            migrationBuilder.CreateIndex(
                name: "IX_Marcas_EmpresaId",
                table: "Marcas",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_IdentificadoresProducto_Codigo",
                table: "IdentificadoresProducto",
                column: "Codigo");

            migrationBuilder.CreateIndex(
                name: "IX_IdentificadoresProducto_EmpresaId",
                table: "IdentificadoresProducto",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_EmpresaId",
                table: "Categorias",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_AtributoValores_AtributoId",
                table: "AtributoValores",
                column: "AtributoId");

            migrationBuilder.CreateIndex(
                name: "IX_Atributos_EmpresaId",
                table: "Atributos",
                column: "EmpresaId");
        }
    }
}
