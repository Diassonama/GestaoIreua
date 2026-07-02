using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IREUA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarEstruturaIgrejaVisitantes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF COL_LENGTH('dbo.Visitantes', 'EstruturaIgrejaId') IS NULL
                BEGIN
                    ALTER TABLE dbo.Visitantes
                    ADD EstruturaIgrejaId INT NULL;
                END
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_Visitantes_EstruturaIgrejaId'
                      AND object_id = OBJECT_ID('dbo.Visitantes')
                )
                BEGIN
                    CREATE INDEX IX_Visitantes_EstruturaIgrejaId ON dbo.Visitantes(EstruturaIgrejaId);
                END
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.foreign_keys
                    WHERE name = 'FK_Visitantes_EstruturasIgreja'
                )
                BEGIN
                    ALTER TABLE dbo.Visitantes WITH CHECK
                    ADD CONSTRAINT FK_Visitantes_EstruturasIgreja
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
                    WHERE name = 'FK_Visitantes_EstruturasIgreja'
                )
                BEGIN
                    ALTER TABLE dbo.Visitantes DROP CONSTRAINT FK_Visitantes_EstruturasIgreja;
                END
                """);

            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = 'IX_Visitantes_EstruturaIgrejaId'
                      AND object_id = OBJECT_ID('dbo.Visitantes')
                )
                BEGIN
                    DROP INDEX IX_Visitantes_EstruturaIgrejaId ON dbo.Visitantes;
                END
                """);

            migrationBuilder.Sql(
                """
                IF COL_LENGTH('dbo.Visitantes', 'EstruturaIgrejaId') IS NOT NULL
                BEGIN
                    ALTER TABLE dbo.Visitantes DROP COLUMN EstruturaIgrejaId;
                END
                """);
        }
    }
}
