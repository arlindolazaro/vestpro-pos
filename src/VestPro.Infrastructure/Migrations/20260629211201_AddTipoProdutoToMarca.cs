using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VestPro.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTipoProdutoToMarca : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoProduto",
                table: "Marcas",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TipoProduto",
                table: "Marcas");
        }
    }
}
