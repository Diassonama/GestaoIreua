using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IREUA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AtualizarComunidadeEnderecoLiderParaMunicipio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Comunidades_Lider')
                BEGIN
                    ALTER TABLE [Comunidades] DROP CONSTRAINT [FK_Comunidades_Lider];
                END
                """);

            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK__Comunidad__Ender__71D1E811')
                BEGIN
                    ALTER TABLE [Comunidades] DROP CONSTRAINT [FK__Comunidad__Ender__71D1E811];
                END
                """);

            migrationBuilder.AddColumn<string>(
                name: "Bairro",
                table: "Comunidades",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int?>(
                name: "MunicipioId",
                table: "Comunidades",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NomeLider",
                table: "Comunidades",
                type: "varchar(150)",
                unicode: false,
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Rua",
                table: "Comunidades",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE c
                SET
                    c.Bairro = ISNULL(e.Bairro, ''),
                    c.Rua = e.Rua,
                    c.MunicipioId = e.MunicipioId
                FROM Comunidades c
                LEFT JOIN Enderecos e ON c.EnderecoId = e.Id;
                """);

            migrationBuilder.Sql(
                """
                UPDATE c
                SET c.NomeLider = p.Nome
                FROM Comunidades c
                LEFT JOIN Pessoas p ON c.LiderComunidadeId = p.Id;
                """);

            migrationBuilder.Sql(
                """
                DECLARE @MunicipioPadrao INT;
                SELECT TOP (1) @MunicipioPadrao = Id FROM Municipios ORDER BY Id;

                IF @MunicipioPadrao IS NOT NULL
                BEGIN
                    UPDATE Comunidades
                    SET MunicipioId = @MunicipioPadrao
                    WHERE MunicipioId IS NULL;
                END
                """);

            migrationBuilder.Sql(
                """
                UPDATE Comunidades
                SET Bairro = ''
                WHERE Bairro IS NULL;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Bairro",
                table: "Comunidades",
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
                table: "Comunidades",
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
                    WHERE name = 'IX_Comunidades_EnderecoId'
                      AND object_id = OBJECT_ID('dbo.Comunidades')
                )
                BEGIN
                    DROP INDEX [IX_Comunidades_EnderecoId] ON [Comunidades];
                END
                """);

            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_Comunidades_LiderComunidadeId'
                      AND object_id = OBJECT_ID('dbo.Comunidades')
                )
                BEGIN
                    DROP INDEX [IX_Comunidades_LiderComunidadeId] ON [Comunidades];
                END
                """);

            migrationBuilder.Sql(
                """
                IF COL_LENGTH('dbo.Comunidades', 'EnderecoId') IS NOT NULL
                BEGIN
                    ALTER TABLE [Comunidades] DROP COLUMN [EnderecoId];
                END
                """);

            migrationBuilder.Sql(
                """
                IF COL_LENGTH('dbo.Comunidades', 'LiderComunidadeId') IS NOT NULL
                BEGIN
                    ALTER TABLE [Comunidades] DROP COLUMN [LiderComunidadeId];
                END
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Comunidades_MunicipioId",
                table: "Comunidades",
                column: "MunicipioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comunidades_Municipios",
                table: "Comunidades",
                column: "MunicipioId",
                principalTable: "Municipios",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comunidades_Municipios",
                table: "Comunidades");

            migrationBuilder.DropIndex(
                name: "IX_Comunidades_MunicipioId",
                table: "Comunidades");

            migrationBuilder.DropColumn(
                name: "Bairro",
                table: "Comunidades");

            migrationBuilder.DropColumn(
                name: "MunicipioId",
                table: "Comunidades");

            migrationBuilder.DropColumn(
                name: "NomeLider",
                table: "Comunidades");

            migrationBuilder.DropColumn(
                name: "Rua",
                table: "Comunidades");

            migrationBuilder.AddColumn<int>(
                name: "EnderecoId",
                table: "Comunidades",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LiderComunidadeId",
                table: "Comunidades",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comunidades_EnderecoId",
                table: "Comunidades",
                column: "EnderecoId");

            migrationBuilder.CreateIndex(
                name: "IX_Comunidades_LiderComunidadeId",
                table: "Comunidades",
                column: "LiderComunidadeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comunidades_Lider",
                table: "Comunidades",
                column: "LiderComunidadeId",
                principalTable: "Pessoas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK__Comunidad__Ender__71D1E811",
                table: "Comunidades",
                column: "EnderecoId",
                principalTable: "Enderecos",
                principalColumn: "Id");
        }
    }
}
