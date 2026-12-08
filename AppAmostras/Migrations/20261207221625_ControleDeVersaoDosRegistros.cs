using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppAmostras.Migrations
{
    /// <inheritdoc />
    public partial class ControleDeVersaoDosRegistros : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Versao",
                table: "Status",
                type: "rowversion",
                rowVersion: true,
                nullable: false);

            migrationBuilder.AddColumn<byte[]>(
                name: "Versao",
                table: "Amostras",
                type: "rowversion",
                rowVersion: true,
                nullable: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Versao",
                table: "Status");

            migrationBuilder.DropColumn(
                name: "Versao",
                table: "Amostras");
        }
    }
}
