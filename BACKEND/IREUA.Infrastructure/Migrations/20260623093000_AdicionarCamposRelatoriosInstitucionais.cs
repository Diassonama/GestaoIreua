using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IREUA.Infrastructure.Migrations
{
    public partial class AdicionarCamposRelatoriosInstitucionais : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH('dbo.Pessoas', 'FormacaoAcademica') IS NULL
                    ALTER TABLE dbo.Pessoas ADD FormacaoAcademica VARCHAR(150) NULL;

                IF COL_LENGTH('dbo.Pessoas', 'FormacaoReligiosa') IS NULL
                    ALTER TABLE dbo.Pessoas ADD FormacaoReligiosa VARCHAR(150) NULL;

                IF COL_LENGTH('dbo.Comunidades', 'NumeroEstimadoFieis') IS NULL
                    ALTER TABLE dbo.Comunidades ADD NumeroEstimadoFieis INT NULL;

                IF COL_LENGTH('dbo.Comunidades', 'ResponsavelProvincial') IS NULL
                    ALTER TABLE dbo.Comunidades ADD ResponsavelProvincial VARCHAR(150) NULL;

                IF COL_LENGTH('dbo.Comunidades', 'ResponsavelMunicipal') IS NULL
                    ALTER TABLE dbo.Comunidades ADD ResponsavelMunicipal VARCHAR(150) NULL;

                IF COL_LENGTH('dbo.Comunidades', 'ResponsavelLocal') IS NULL
                    ALTER TABLE dbo.Comunidades ADD ResponsavelLocal VARCHAR(150) NULL;

                IF COL_LENGTH('dbo.EstruturasIgreja', 'NumeroEstimadoFieis') IS NULL
                    ALTER TABLE dbo.EstruturasIgreja ADD NumeroEstimadoFieis INT NULL;

                IF COL_LENGTH('dbo.EstruturasIgreja', 'ResponsavelProvincial') IS NULL
                    ALTER TABLE dbo.EstruturasIgreja ADD ResponsavelProvincial VARCHAR(150) NULL;

                IF COL_LENGTH('dbo.EstruturasIgreja', 'ResponsavelMunicipal') IS NULL
                    ALTER TABLE dbo.EstruturasIgreja ADD ResponsavelMunicipal VARCHAR(150) NULL;

                IF COL_LENGTH('dbo.EstruturasIgreja', 'ResponsavelLocal') IS NULL
                    ALTER TABLE dbo.EstruturasIgreja ADD ResponsavelLocal VARCHAR(150) NULL;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH('dbo.EstruturasIgreja', 'ResponsavelLocal') IS NOT NULL
                    ALTER TABLE dbo.EstruturasIgreja DROP COLUMN ResponsavelLocal;

                IF COL_LENGTH('dbo.EstruturasIgreja', 'ResponsavelMunicipal') IS NOT NULL
                    ALTER TABLE dbo.EstruturasIgreja DROP COLUMN ResponsavelMunicipal;

                IF COL_LENGTH('dbo.EstruturasIgreja', 'ResponsavelProvincial') IS NOT NULL
                    ALTER TABLE dbo.EstruturasIgreja DROP COLUMN ResponsavelProvincial;

                IF COL_LENGTH('dbo.EstruturasIgreja', 'NumeroEstimadoFieis') IS NOT NULL
                    ALTER TABLE dbo.EstruturasIgreja DROP COLUMN NumeroEstimadoFieis;

                IF COL_LENGTH('dbo.Comunidades', 'ResponsavelLocal') IS NOT NULL
                    ALTER TABLE dbo.Comunidades DROP COLUMN ResponsavelLocal;

                IF COL_LENGTH('dbo.Comunidades', 'ResponsavelMunicipal') IS NOT NULL
                    ALTER TABLE dbo.Comunidades DROP COLUMN ResponsavelMunicipal;

                IF COL_LENGTH('dbo.Comunidades', 'ResponsavelProvincial') IS NOT NULL
                    ALTER TABLE dbo.Comunidades DROP COLUMN ResponsavelProvincial;

                IF COL_LENGTH('dbo.Comunidades', 'NumeroEstimadoFieis') IS NOT NULL
                    ALTER TABLE dbo.Comunidades DROP COLUMN NumeroEstimadoFieis;

                IF COL_LENGTH('dbo.Pessoas', 'FormacaoReligiosa') IS NOT NULL
                    ALTER TABLE dbo.Pessoas DROP COLUMN FormacaoReligiosa;

                IF COL_LENGTH('dbo.Pessoas', 'FormacaoAcademica') IS NOT NULL
                    ALTER TABLE dbo.Pessoas DROP COLUMN FormacaoAcademica;
                """);
        }
    }
}
