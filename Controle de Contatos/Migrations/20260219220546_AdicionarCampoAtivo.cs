using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Controle_de_Contatos.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarCampoAtivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Contatos",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Contatos");
        }
    }
}
