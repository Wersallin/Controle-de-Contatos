using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Controle_de_Contatos.Migrations
{
    /// <inheritdoc />
    public partial class TornarUsuarioIdObrigatorio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Primeiro, remove os contatos que não têm UsuarioId
            migrationBuilder.Sql("DELETE FROM Contatos WHERE UsuarioId IS NULL");

            // Depois, torna a coluna NOT NULL
            migrationBuilder.AlterColumn<int>(
                name: "UsuarioId",
                table: "Contatos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Reverte a alteração - volta a ser NULLABLE
            migrationBuilder.AlterColumn<int>(
                name: "UsuarioId",
                table: "Contatos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}