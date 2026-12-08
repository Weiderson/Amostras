using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppAmostras.Migrations
{
    /// <inheritdoc />
    public partial class ProtegerAmostrasEStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [Amostras] WHERE DATALENGTH([Codigo]) > 900)
                    THROW 51001, N'Existem códigos com mais de 450 caracteres. Corrija os registros antes de aplicar a migração.', 1;

                IF EXISTS (
                    SELECT 1 FROM [Amostras]
                    GROUP BY [Codigo] COLLATE Latin1_General_100_CI_AS
                    HAVING COUNT(*) > 1)
                    THROW 51002, N'Existem códigos de amostra duplicados. Corrija os registros antes de aplicar a migração.', 1;

                IF EXISTS (
                    SELECT 1 FROM [Status]
                    GROUP BY [Descricao] COLLATE Latin1_General_100_CI_AS
                    HAVING COUNT(*) > 1)
                    THROW 51003, N'Existem descrições de status duplicadas. Corrija os registros antes de aplicar a migração.', 1;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_Amostras_Status_StatusId",
                table: "Amostras");

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "Status",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                collation: "Latin1_General_100_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<bool>(
                name: "FinalizaAmostra",
                table: "Status",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("""
                EXEC(N'UPDATE [Status] SET [FinalizaAmostra] = 1
                    WHERE LTRIM(RTRIM([Descricao])) = N''FINALIZADA''');
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Codigo",
                table: "Amostras",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                collation: "Latin1_General_100_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Status_Descricao",
                table: "Status",
                column: "Descricao",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Amostras_Codigo",
                table: "Amostras",
                column: "Codigo",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Amostras_Status_StatusId",
                table: "Amostras",
                column: "StatusId",
                principalTable: "Status",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Amostras_Status_StatusId",
                table: "Amostras");

            migrationBuilder.DropIndex(
                name: "IX_Status_Descricao",
                table: "Status");

            migrationBuilder.DropIndex(
                name: "IX_Amostras_Codigo",
                table: "Amostras");

            migrationBuilder.DropColumn(
                name: "FinalizaAmostra",
                table: "Status");

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "Status",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldCollation: "Latin1_General_100_CI_AS");

            migrationBuilder.AlterColumn<string>(
                name: "Codigo",
                table: "Amostras",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldCollation: "Latin1_General_100_CI_AS");

            migrationBuilder.AddForeignKey(
                name: "FK_Amostras_Status_StatusId",
                table: "Amostras",
                column: "StatusId",
                principalTable: "Status",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
