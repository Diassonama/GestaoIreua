using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/Pessoa")]
public sealed class PessoaController : LegacyCrudController<Pessoa>
{
    private readonly IREUADbContext _dbContext;
    private readonly IWebHostEnvironment _environment;

    public PessoaController(IMediator mediator, IREUADbContext dbContext, IWebHostEnvironment environment) : base(mediator)
    {
        _dbContext = dbContext;
        _environment = environment;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] Pessoa entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar-ministro com DTO.");
    }


    [HttpPost("cadastrar-ministro")]
    public async Task<IActionResult> CadastrarMinistro([FromBody] CriarPessoaMinistroDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var numeroDocumentoNormalizado = dto.NumeroDocumento.Trim().ToUpperInvariant();
            var estruturaIgrejaId = dto.EstruturaIgrejaId.HasValue && dto.EstruturaIgrejaId.Value > 0
                ? dto.EstruturaIgrejaId
                : null;

            var documentoExiste = await _dbContext.Pessoas
                .AnyAsync(
                    p => p.NumeroDocumento != null && p.NumeroDocumento.ToUpper() == numeroDocumentoNormalizado,
                    cancellationToken);

            if (documentoExiste)
            {
                return BadRequest(new
                {
                    mensagem = "Ja existe um Ministro de Culto cadastrado com este numero de Bilhete de Identidade."
                });
            }

            var strategy = _dbContext.Database.CreateExecutionStrategy();
            Pessoa? novaPessoa = null;

            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    novaPessoa = new Pessoa(
                        dto.Nome,
                        dto.TipoPessoaId,
                        dto.ComunidadeId,
                        numeroDocumentoNormalizado,
                        dto.FuncaoId,
                        estruturaIgrejaId,
                        dto.DataNascimento,
                        dto.GeneroId,
                        dto.EstadoCivilId);

                    _dbContext.Pessoas.Add(novaPessoa);
                    await _dbContext.SaveChangesAsync(cancellationToken);

                   /*  if (dto.FuncaoId.HasValue)
                    {
                        var primeiroHistorico = new HistoricoFuncoesEclesiastica
                        {
                            PessoaId = novaPessoa.Id,
                            FuncaoId = dto.FuncaoId.Value,
                            DataNomeacao = dto.DataNomeacao,
                            LocalNomeacao = dto.LocalNomeacao ?? string.Empty,
                            Oficiante = dto.Oficiante,
                            Observacoes = string.IsNullOrWhiteSpace(dto.Observacoes)
                                ? "Cadastro inicial realizado no sistema integrado."
                                : dto.Observacoes,
                            DataRegisto = DateTime.UtcNow
                        };

                        _dbContext.HistoricoFuncoesEclesiasticas.Add(primeiroHistorico);
                        await _dbContext.SaveChangesAsync(cancellationToken);
                    } */

                    await transaction.CommitAsync(cancellationToken);
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            });

            return Ok(novaPessoa);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPost("cadastrar")]
    public Task<IActionResult> Cadastrar([FromBody] CriarPessoaMinistroDto dto, CancellationToken cancellationToken)
    {
        return CadastrarMinistro(dto, cancellationToken);
    }

    [HttpPost("{id:int}/foto")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadFoto([FromRoute] int id, IFormFile foto, CancellationToken cancellationToken)
    {
        if (foto.Length == 0)
        {
            return BadRequest(new { mensagem = "Selecione uma imagem válida." });
        }

        var extensoesPermitidas = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp" };
        var extensao = Path.GetExtension(foto.FileName);
        if (!extensoesPermitidas.Contains(extensao))
        {
            return BadRequest(new { mensagem = "A foto deve estar em JPG, PNG ou WEBP." });
        }

        var contentTypeProvider = new FileExtensionContentTypeProvider();
        if (!contentTypeProvider.TryGetContentType(foto.FileName, out var contentType)
            || !contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { mensagem = "O ficheiro informado não é uma imagem." });
        }

        var pessoa = await _dbContext.Pessoas.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (pessoa is null)
        {
            return NotFound(new { mensagem = "Pessoa não encontrada." });
        }

        var webRoot = _environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
        {
            webRoot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        }

        var pasta = Path.Combine(webRoot, "uploads", "pessoas");
        Directory.CreateDirectory(pasta);
        var nomeFicheiro = $"pessoa-{id}-{Guid.NewGuid():N}{extensao.ToLowerInvariant()}";
        var caminho = Path.Combine(pasta, nomeFicheiro);

        await using (var stream = System.IO.File.Create(caminho))
        {
            await foto.CopyToAsync(stream, cancellationToken);
        }

        var url = $"/uploads/pessoas/{nomeFicheiro}";
        pessoa.AlterarFoto(url);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new { fotoUrl = url });
    }
}
