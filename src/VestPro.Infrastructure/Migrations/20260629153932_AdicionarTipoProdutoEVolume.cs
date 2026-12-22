using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VestPro.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarTipoProdutoEVolume : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Variacoes_ProdutoId_CorId_TamanhoId",
                table: "Variacoes");

            migrationBuilder.AlterColumn<int>(
                name: "TamanhoId",
                table: "Variacoes",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "CorId",
                table: "Variacoes",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<string>(
                name: "TipoPerfume",
                table: "Variacoes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoProduto",
                table: "Variacoes",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "VolumeMl",
                table: "Variacoes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoProduto",
                table: "Produtos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Variacoes_ProdutoId_CorId_TamanhoId_VolumeMl_TipoPerfume",
                table: "Variacoes",
                columns: new[] { "ProdutoId", "CorId", "TamanhoId", "VolumeMl", "TipoPerfume" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Variacoes_ProdutoId_CorId_TamanhoId_VolumeMl_TipoPerfume",
                table: "Variacoes");

            migrationBuilder.DropColumn(
                name: "TipoPerfume",
                table: "Variacoes");

            migrationBuilder.DropColumn(
                name: "TipoProduto",
                table: "Variacoes");

            migrationBuilder.DropColumn(
                name: "VolumeMl",
                table: "Variacoes");

            migrationBuilder.DropColumn(
                name: "TipoProduto",
                table: "Produtos");

            migrationBuilder.AlterColumn<int>(
                name: "TamanhoId",
                table: "Variacoes",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CorId",
                table: "Variacoes",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Variacoes_ProdutoId_CorId_TamanhoId",
                table: "Variacoes",
                columns: new[] { "ProdutoId", "CorId", "TamanhoId" },
                unique: true);
        }
    }
}
