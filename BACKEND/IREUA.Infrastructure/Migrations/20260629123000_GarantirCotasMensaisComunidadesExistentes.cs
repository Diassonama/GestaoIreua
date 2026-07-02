using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IREUA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GarantirCotasMensaisComunidadesExistentes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DECLARE @ConfiguracaoId INT;
                DECLARE @AnoExercicio INT;
                DECLARE @ValorCotaMensalPadrao DECIMAL(18, 2);
                DECLARE @DiaVencimentoCota INT;

                SELECT TOP (1)
                    @ConfiguracaoId = Id,
                    @AnoExercicio = AnoExercicio,
                    @ValorCotaMensalPadrao = ValorCotaMensalPadrao,
                    @DiaVencimentoCota = DiaVencimentoCota
                FROM dbo.ConfiguracaoSistema
                ORDER BY Id DESC;

                IF @ConfiguracaoId IS NULL
                BEGIN
                    THROW 50001, 'Configuracao global nao instalada.', 1;
                END;

                WITH Meses AS (
                    SELECT 1 AS Mes UNION ALL
                    SELECT 2 UNION ALL
                    SELECT 3 UNION ALL
                    SELECT 4 UNION ALL
                    SELECT 5 UNION ALL
                    SELECT 6 UNION ALL
                    SELECT 7 UNION ALL
                    SELECT 8 UNION ALL
                    SELECT 9 UNION ALL
                    SELECT 10 UNION ALL
                    SELECT 11 UNION ALL
                    SELECT 12
                )
                INSERT INTO dbo.CotasMensaisComunidade
                    (ComunidadeId, Mes, Ano, ValorObrigatorio, ValorPago, DataVencimento, NumeroFatura, StatusPagamento)
                SELECT
                    Comunidade.Id,
                    Meses.Mes,
                    @AnoExercicio,
                    @ValorCotaMensalPadrao,
                    0,
                    DATEFROMPARTS(
                        @AnoExercicio,
                        Meses.Mes,
                        CASE
                            WHEN @DiaVencimentoCota > DAY(EOMONTH(DATEFROMPARTS(@AnoExercicio, Meses.Mes, 1)))
                            THEN DAY(EOMONTH(DATEFROMPARTS(@AnoExercicio, Meses.Mes, 1)))
                            ELSE @DiaVencimentoCota
                        END),
                    CONCAT('FT COM', Comunidade.Id, '/', Meses.Mes, '-', @AnoExercicio),
                    'PENDENTE'
                FROM dbo.Comunidades AS Comunidade
                CROSS JOIN Meses
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM dbo.CotasMensaisComunidade AS Cota
                    WHERE Cota.ComunidadeId = Comunidade.Id
                      AND Cota.Mes = Meses.Mes
                      AND Cota.Ano = @AnoExercicio
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
