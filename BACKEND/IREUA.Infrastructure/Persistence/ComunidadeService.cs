using IREUA.Application.Abstractions.Persistence;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Persistence;

public sealed class ComunidadeService : IComunidadeService
{
    private const string ChaveControlo = "COMUNIDADE";
    private const string PrefixoCodigo = "COM";

    private readonly IREUADbContext _dbContext;

    public ComunidadeService(IREUADbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Comunidade> CriarComunidadeAsync(CriarComunidadeDto dto, CancellationToken cancellationToken = default)
    {
        var strategy = _dbContext.Database.CreateExecutionStrategy();

        Comunidade? novaComunidade = null;

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                // Lê e tranca a linha de controlo com ROWLOCK + XLOCK para evitar concorrência
                var controlo = await _dbContext.ControloSequencialGlobals
                    .FromSqlRaw(
                        "SELECT * FROM ControloSequencialGlobal WITH (ROWLOCK, XLOCK) WHERE Chave = {0}",
                        ChaveControlo)
                    .FirstOrDefaultAsync(cancellationToken);

                if (controlo is null)
                {
                    throw new InvalidOperationException(
                        $"Configuracao de controlo sequencial nao encontrada para a chave '{ChaveControlo}'.");
                }

                controlo.Incrementar();
                _dbContext.ControloSequencialGlobals.Update(controlo);

                novaComunidade = new Comunidade(
                    dto.Nome,
                    dto.Bairro,
                    dto.MunicipioId,
                    dto.Rua,
                    dto.NomeLider,
                    dto.NumeroEstimadoFieis,
                    dto.NumeroHomens,
                    dto.NumeroMulheres,
                    dto.NumeroJovens,
                    dto.NumeroCriancas,
                    dto.ResponsavelProvincial,
                    dto.ResponsavelMunicipal,
                    dto.ResponsavelLocal);

                var codigo = $"{PrefixoCodigo}-{controlo.UltimoNumero.ToString().PadLeft(4, '0')}";
                novaComunidade.DefinirCodigo(codigo);

                _dbContext.Comunidades.Add(novaComunidade);
                await _dbContext.SaveChangesAsync(cancellationToken);

                await CriarCotasMensaisDaComunidadeAsync(novaComunidade, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });

        return novaComunidade!;
    }

    public async Task<Comunidade?> AtualizarComunidadeAsync(
        int id,
        CriarComunidadeDto dto,
        CancellationToken cancellationToken = default)
    {
        var comunidade = await _dbContext.Comunidades
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (comunidade is null)
        {
            return null;
        }

        comunidade.AlterarNome(dto.Nome);
        comunidade.AlterarEndereco(dto.Bairro, dto.MunicipioId, dto.Rua);
        comunidade.AlterarNomeLider(dto.NomeLider);
        comunidade.AlterarDadosRelatorio(
            dto.NumeroEstimadoFieis,
            dto.NumeroHomens,
            dto.NumeroMulheres,
            dto.NumeroJovens,
            dto.NumeroCriancas,
            dto.ResponsavelProvincial,
            dto.ResponsavelMunicipal,
            dto.ResponsavelLocal);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return comunidade;
    }

    private async Task CriarCotasMensaisDaComunidadeAsync(Comunidade comunidade, CancellationToken cancellationToken)
    {
        var configuracao = await _dbContext.ConfiguracaoSistemas
            .OrderByDescending(c => c.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (configuracao is null)
        {
            throw new InvalidOperationException("Configuracao global nao instalada.");
        }

        var anoExercicio = configuracao.AnoExercicio;

        var cotasExistentes = await _dbContext.CotasMensaisComunidades
            .Where(c => c.ComunidadeId == comunidade.Id && c.Ano == anoExercicio)
            .Select(c => c.Mes)
            .ToListAsync(cancellationToken);

        var mesesComCota = cotasExistentes.ToHashSet();

        for (var mes = 1; mes <= 12; mes++)
        {
            if (mesesComCota.Contains(mes))
            {
                continue;
            }

            var ultimoDiaDoMes = DateTime.DaysInMonth(anoExercicio, mes);
            var diaVencimento = Math.Min(configuracao.DiaVencimentoCota, ultimoDiaDoMes);
            var dataVencimento = new DateOnly(anoExercicio, mes, diaVencimento);

            var novaCota = new CotasMensaisComunidade(
                comunidade.Id,
                mes,
                anoExercicio,
                configuracao.ValorCotaMensalPadrao,
                dataVencimento);

            novaCota.DefinirNumeroFatura($"FT COM-0{comunidade.Id}/{mes}-{anoExercicio}");
            await _dbContext.CotasMensaisComunidades.AddAsync(novaCota, cancellationToken);
        }
    }
}
