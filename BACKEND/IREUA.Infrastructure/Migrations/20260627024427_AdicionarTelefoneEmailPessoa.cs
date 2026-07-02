using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IREUA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarTelefoneEmailPessoa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF COL_LENGTH('dbo.Pessoas', 'Telefone') IS NULL
                BEGIN
                    ALTER TABLE dbo.Pessoas ADD Telefone VARCHAR(30) NULL;
                END
                """);

            migrationBuilder.Sql(
                """
                IF COL_LENGTH('dbo.Pessoas', 'Email') IS NULL
                BEGIN
                    ALTER TABLE dbo.Pessoas ADD Email VARCHAR(150) NULL;
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF COL_LENGTH('dbo.Pessoas', 'Email') IS NOT NULL
                BEGIN
                    ALTER TABLE dbo.Pessoas DROP COLUMN Email;
                END
                """);

            migrationBuilder.Sql(
                """
                IF COL_LENGTH('dbo.Pessoas', 'Telefone') IS NOT NULL
                BEGIN
                    ALTER TABLE dbo.Pessoas DROP COLUMN Telefone;
                END
                """);
        }
    }
}
