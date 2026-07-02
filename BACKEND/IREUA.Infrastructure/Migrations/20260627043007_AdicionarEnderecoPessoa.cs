using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IREUA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarEnderecoPessoa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Bairro",
                table: "Pessoas",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MunicipioId",
                table: "Pessoas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Rua",
                table: "Pessoas",
                type: "varchar(150)",
                unicode: false,
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pessoas_MunicipioId",
                table: "Pessoas",
                column: "MunicipioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pessoas_Municipio",
                table: "Pessoas",
                column: "MunicipioId",
                principalTable: "Municipios",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pessoas_Municipio",
                table: "Pessoas");

            migrationBuilder.DropIndex(
                name: "IX_Pessoas_MunicipioId",
                table: "Pessoas");

            migrationBuilder.DropColumn(
                name: "Bairro",
                table: "Pessoas");

            migrationBuilder.DropColumn(
                name: "MunicipioId",
                table: "Pessoas");

            migrationBuilder.DropColumn(
                name: "Rua",
                table: "Pessoas");
        }
    }
}
