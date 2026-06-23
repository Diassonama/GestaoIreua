using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IREUA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AjustarPessoaComunidadeEstruturaGeneroeEstadoCivil : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF COL_LENGTH('dbo.Pessoas', 'EstruturaIgrejaId') IS NULL
                BEGIN
                    ALTER TABLE dbo.Pessoas
                    ADD EstruturaIgrejaId INT NULL;
                END
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_Pessoas_EstruturaIgrejaId'
                      AND object_id = OBJECT_ID('dbo.Pessoas')
                )
                BEGIN
                    CREATE INDEX IX_Pessoas_EstruturaIgrejaId ON dbo.Pessoas(EstruturaIgrejaId);
                END
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.foreign_keys
                    WHERE name = 'FK__Pessoas__Estrutu__7E37BEF6'
                )
                BEGIN
                    ALTER TABLE dbo.Pessoas WITH CHECK
                    ADD CONSTRAINT FK__Pessoas__Estrutu__7E37BEF6
                    FOREIGN KEY (EstruturaIgrejaId) REFERENCES dbo.EstruturasIgreja(Id);
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.foreign_keys
                    WHERE name = 'FK__Pessoas__Estrutu__7E37BEF6'
                )
                BEGIN
                    ALTER TABLE dbo.Pessoas DROP CONSTRAINT FK__Pessoas__Estrutu__7E37BEF6;
                END
                """);

            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_Pessoas_EstruturaIgrejaId'
                      AND object_id = OBJECT_ID('dbo.Pessoas')
                )
                BEGIN
                    DROP INDEX IX_Pessoas_EstruturaIgrejaId ON dbo.Pessoas;
                END
                """);

            migrationBuilder.Sql(
                """
                IF COL_LENGTH('dbo.Pessoas', 'EstruturaIgrejaId') IS NOT NULL
                BEGIN
                    ALTER TABLE dbo.Pessoas DROP COLUMN EstruturaIgrejaId;
                END
                """);
        }
    }
}
