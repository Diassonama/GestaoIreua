using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IREUA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AtualizarEstruturasIgrejaEnderecoParaMunicipio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK__Estrutura__Ender__114A936A')
                BEGIN
                    ALTER TABLE [EstruturasIgreja] DROP CONSTRAINT [FK__Estrutura__Ender__114A936A];
                END
                """);

            migrationBuilder.AddColumn<string>(
                name: "Bairro",
                table: "EstruturasIgreja",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int?>(
                name: "MunicipioId",
                table: "EstruturasIgreja",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NomeLider",
                table: "EstruturasIgreja",
                type: "varchar(150)",
                unicode: false,
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Rua",
                table: "EstruturasIgreja",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE e
                SET
                    e.Bairro = ISNULL(en.Bairro, ''),
                    e.Rua = en.Rua,
                    e.MunicipioId = en.MunicipioId
                FROM EstruturasIgreja e
                LEFT JOIN Enderecos en ON e.EnderecoId = en.Id;
                """);

            migrationBuilder.Sql(
                """
                DECLARE @MunicipioPadrao INT;
                SELECT TOP (1) @MunicipioPadrao = Id FROM Municipios ORDER BY Id;

                IF @MunicipioPadrao IS NOT NULL
                BEGIN
                    UPDATE EstruturasIgreja
                    SET MunicipioId = @MunicipioPadrao
                    WHERE MunicipioId IS NULL;
                END
                """);

            migrationBuilder.Sql(
                """
                UPDATE EstruturasIgreja
                SET Bairro = ''
                WHERE Bairro IS NULL;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Bairro",
                table: "EstruturasIgreja",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MunicipioId",
                table: "EstruturasIgreja",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_EstruturasIgreja_EnderecoId'
                      AND object_id = OBJECT_ID('dbo.EstruturasIgreja')
                )
                BEGIN
                    DROP INDEX [IX_EstruturasIgreja_EnderecoId] ON [EstruturasIgreja];
                END
                """);

            migrationBuilder.Sql(
                """
                IF COL_LENGTH('dbo.EstruturasIgreja', 'EnderecoId') IS NOT NULL
                BEGIN
                    ALTER TABLE [EstruturasIgreja] DROP COLUMN [EnderecoId];
                END
                """);

            migrationBuilder.CreateIndex(
                name: "IX_EstruturasIgreja_MunicipioId",
                table: "EstruturasIgreja",
                column: "MunicipioId");

            migrationBuilder.AddForeignKey(
                name: "FK_EstruturasIgreja_Municipios",
                table: "EstruturasIgreja",
                column: "MunicipioId",
                principalTable: "Municipios",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EstruturasIgreja_Municipios",
                table: "EstruturasIgreja");

            migrationBuilder.DropIndex(
                name: "IX_EstruturasIgreja_MunicipioId",
                table: "EstruturasIgreja");

            migrationBuilder.DropColumn(
                name: "Bairro",
                table: "EstruturasIgreja");

            migrationBuilder.DropColumn(
                name: "MunicipioId",
                table: "EstruturasIgreja");

            migrationBuilder.DropColumn(
                name: "NomeLider",
                table: "EstruturasIgreja");

            migrationBuilder.DropColumn(
                name: "Rua",
                table: "EstruturasIgreja");

            migrationBuilder.AddColumn<int>(
                name: "EnderecoId",
                table: "EstruturasIgreja",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EstruturasIgreja_EnderecoId",
                table: "EstruturasIgreja",
                column: "EnderecoId");

            migrationBuilder.AddForeignKey(
                name: "FK__Estrutura__Ender__114A936A",
                table: "EstruturasIgreja",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id");
        }
    }
}
