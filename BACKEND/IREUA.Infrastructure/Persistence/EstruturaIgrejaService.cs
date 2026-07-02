using IREUA.Application.Abstractions.Persistence;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Persistence;

public sealed class EstruturaIgrejaService : IEstruturaIgrejaService
{
    private const string ChaveControlo = "ESTRUTURA";
    private const string PrefixoCodigo = "EST";

    private readonly IREUADbContext _dbContext;

    public EstruturaIgrejaService(IREUADbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<EstruturasIgreja> CriarEstruturaIgrejaAsync(CriarEstruturaIgrejaDto dto, CancellationToken cancellationToken = default)
    {
        var strategy = _dbContext.Database.CreateExecutionStrategy();

        EstruturasIgreja? novaEstrutura = null;

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                // Lê e tranca a linha de controlo com ROWLOCK + XLOCK para evitar concorrência
               /*  var controlo = await _dbContext.ControloSequencialGlobals
                    .FromSqlRaw(
                        "SELECT * FROM ControloSequencialGlobal WITH (ROWLOCK, XLOCK) WHERE Chave = {0}",
                        ChaveControlo)
                    .FirstOrDefaultAsync(cancellationToken);

                if (controlo is null)
                {
                    throw new InvalidOperationException(
                        $"Configuracao de controlo sequencial nao encontrada para a chave '{ChaveControlo}'.");
                } */

               // controlo.Incrementar();
              //  _dbContext.ControloSequencialGlobals.Update(controlo);

               // var credencial = $"{PrefixoCodigo}-{controlo.UltimoNumero.ToString().PadLeft(4, '0')}";

                novaEstrutura = new EstruturasIgreja(
                    dto.ComunidadeId,
                    dto.TipoEstruturaId,
                    dto.Nome,
                    dto.Bairro,
                    dto.MunicipioId,
                    dto.Rua,
                    dto.NomeLider,
                    numeroEstimadoFieis: dto.NumeroEstimadoFieis,
                    numeroHomens: dto.NumeroHomens,
                    numeroMulheres: dto.NumeroMulheres,
                    numeroJovens: dto.NumeroJovens,
                    numeroCriancas: dto.NumeroCriancas,
                    responsavelProvincial: dto.ResponsavelProvincial,
                    responsavelMunicipal: dto.ResponsavelMunicipal,
                    responsavelLocal: dto.ResponsavelLocal
                   );

                _dbContext.EstruturasIgrejas.Add(novaEstrutura);
                await _dbContext.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        });

        return novaEstrutura!;
    }

    public async Task<EstruturasIgreja?> AtualizarEstruturaIgrejaAsync(
        int id,
        CriarEstruturaIgrejaDto dto,
        CancellationToken cancellationToken = default)
    {
        var estrutura = await _dbContext.EstruturasIgrejas
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (estrutura is null)
        {
            return null;
        }

        estrutura.AlterarNome(dto.Nome);
        estrutura.AlterarVinculos(dto.ComunidadeId, dto.TipoEstruturaId);
        estrutura.AlterarEndereco(dto.Bairro, dto.MunicipioId, dto.Rua);
        estrutura.AlterarNomeLider(dto.NomeLider);
        estrutura.AlterarDadosRelatorio(
            dto.NumeroEstimadoFieis,
            dto.NumeroHomens,
            dto.NumeroMulheres,
            dto.NumeroJovens,
            dto.NumeroCriancas,
            dto.ResponsavelProvincial,
            dto.ResponsavelMunicipal,
            dto.ResponsavelLocal);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return estrutura;
    }
}
