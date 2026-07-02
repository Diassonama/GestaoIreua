using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using IREUA.Infrastructure.Persistence.Legacy;
using IREUA.WebAPI.Security;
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

    [HttpGet]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var scope = User.GetTenantScope();
        var query = _dbContext.Pessoas
            .AsNoTracking()
            .Where(item =>
                (!scope.ComunidadeId.HasValue || item.ComunidadeId == scope.ComunidadeId.Value)
                && (!scope.EstruturaIgrejaId.HasValue || item.EstruturaIgrejaId == scope.EstruturaIgrejaId.Value));

        var pessoas = await query
            .Include(item => item.Pais)
            .OrderBy(item => item.Nome)
            .Select(item => new PessoaListaDto(
                item.Id,
                item.Nome,
                item.NumeroDocumento,
                item.TipoPessoaId,
                item.FuncaoId,
                item.ComunidadeId,
                item.EstruturaIgrejaId,
                item.MunicipioId,
                item.PaisId,
                item.Bairro,
                item.Rua,
                item.Pais != null ? item.Pais.PaisNome : item.Nacionalidade,
                item.DataNascimento,
                item.AnoInicioMinisterio,
                item.GeneroId,
                item.EstadoCivilId,
                item.Telefone,
                item.Email,
                item.FormacaoAcademicaId,
                item.FormacaoReligiosaId,
                item.FotoUrl,
                item.IsActive,
                item.DataCriacao))
            .ToListAsync(cancellationToken);

        return Ok(pessoas);
    }

    [HttpGet("{id}")]
    public override async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
    {
        if (!int.TryParse(id, out var pessoaId))
        {
            return BadRequest(new { mensagem = "Identificador inválido." });
        }

        var scope = User.GetTenantScope();
        var pessoa = await _dbContext.Pessoas
            .Include(item => item.Pais)
            .AsNoTracking()
            .Where(item =>
                item.Id == pessoaId
                && (!scope.ComunidadeId.HasValue || item.ComunidadeId == scope.ComunidadeId.Value)
                && (!scope.EstruturaIgrejaId.HasValue || item.EstruturaIgrejaId == scope.EstruturaIgrejaId.Value))
            .Select(item => new PessoaListaDto(
                item.Id,
                item.Nome,
                item.NumeroDocumento,
                item.TipoPessoaId,
                item.FuncaoId,
                item.ComunidadeId,
                item.EstruturaIgrejaId,
                item.MunicipioId,
                item.PaisId,
                item.Bairro,
                item.Rua,
                item.Pais != null ? item.Pais.PaisNome : item.Nacionalidade,
                item.DataNascimento,
                item.AnoInicioMinisterio,
                item.GeneroId,
                item.EstadoCivilId,
                item.Telefone,
                item.Email,
                item.FormacaoAcademicaId,
                item.FormacaoReligiosaId,
                item.FotoUrl,
                item.IsActive,
                item.DataCriacao))
            .SingleOrDefaultAsync(cancellationToken);

        return pessoa is null ? NotFound() : Ok(pessoa);
    }

    [HttpGet("selecionar")]
    public async Task<IActionResult> Selecionar(CancellationToken cancellationToken)
    {
        var scope = User.GetTenantScope();
        var pessoas = await _dbContext.Pessoas
            .AsNoTracking()
            .Where(item =>
                item.IsActive
                && (!scope.ComunidadeId.HasValue || item.ComunidadeId == scope.ComunidadeId.Value)
                && (!scope.EstruturaIgrejaId.HasValue || item.EstruturaIgrejaId == scope.EstruturaIgrejaId.Value))
            .OrderBy(item => item.Nome)
            .Select(item => new OpcaoSelecaoDto(item.Id, item.Nome, item.ComunidadeId))
            .ToListAsync(cancellationToken);

        return Ok(pessoas);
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
            if (!EscopoPermitePessoa(dto.ComunidadeId, estruturaIgrejaId))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Não tem permissão para cadastrar pessoas fora do seu escopo." });
            }

            var tipoPessoa = await _dbContext.TipoPessoas
                .AsNoTracking()
                .SingleOrDefaultAsync(item => item.Id == dto.TipoPessoaId, cancellationToken);

            if (tipoPessoa is null)
            {
                return BadRequest(new { mensagem = "Tipo de pessoa inválido." });
            }

            var formacaoAcademicaNaoInformadaId = await ObterFormacaoAcademicaNaoInformadaIdAsync(cancellationToken);
            var formacaoReligiosaNaoInformadaId = await ObterFormacaoReligiosaNaoInformadaIdAsync(cancellationToken);
            var formacaoAcademicaId = dto.FormacaoAcademicaId is > 0
                ? dto.FormacaoAcademicaId.Value
                : formacaoAcademicaNaoInformadaId;
            var formacaoReligiosaId = dto.FormacaoReligiosaId is > 0
                ? dto.FormacaoReligiosaId.Value
                : formacaoReligiosaNaoInformadaId;
            var nacionalidade = await ObterPaisNomeAsync(dto.PaisId, dto.Nacionalidade, cancellationToken);

            if (EhServo(tipoPessoa) && (formacaoAcademicaId == formacaoAcademicaNaoInformadaId || formacaoReligiosaId == formacaoReligiosaNaoInformadaId))
            {
                return BadRequest(new { mensagem = "Para Servo, informe a formação académica e a formação religiosa." });
            }

            if (EhServo(tipoPessoa) && !AnoInicioMinisterioValido(dto.AnoInicioMinisterio))
            {
                return BadRequest(new { mensagem = "Para Servo, informe um ano de início do ministério válido." });
            }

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
                        dto.MunicipioId,
                        dto.PaisId,
                        dto.Bairro,
                        dto.Rua,
                        dto.DataNascimento,
                        dto.AnoInicioMinisterio,
                        nacionalidade,
                        dto.GeneroId,
                        dto.EstadoCivilId,
                        dto.Telefone,
                        dto.Email,
                        formacaoAcademica: dto.FormacaoAcademica,
                        formacaoReligiosa: dto.FormacaoReligiosa,
                        formacaoAcademicaId: formacaoAcademicaId,
                        formacaoReligiosaId: formacaoReligiosaId);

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

    [HttpPut("atualizar/{id:int}")]
    public async Task<IActionResult> Atualizar(
        [FromRoute] int id,
        [FromBody] CriarPessoaMinistroDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            var scope = User.GetTenantScope();
            var pessoa = await _dbContext.Pessoas
                .Where(item =>
                    item.Id == id
                    && (!scope.ComunidadeId.HasValue || item.ComunidadeId == scope.ComunidadeId.Value)
                    && (!scope.EstruturaIgrejaId.HasValue || item.EstruturaIgrejaId == scope.EstruturaIgrejaId.Value))
                .SingleOrDefaultAsync(cancellationToken);
            if (pessoa is null)
            {
                return NotFound(new { mensagem = "Pessoa não encontrada." });
            }

            var tipoPessoa = await _dbContext.TipoPessoas
                .AsNoTracking()
                .SingleOrDefaultAsync(item => item.Id == dto.TipoPessoaId, cancellationToken);

            if (tipoPessoa is null)
            {
                return BadRequest(new { mensagem = "Tipo de pessoa inválido." });
            }

            var numeroDocumentoNormalizado = dto.NumeroDocumento.Trim().ToUpperInvariant();
            var documentoExiste = await _dbContext.Pessoas
                .AnyAsync(
                    item => item.Id != id
                        && item.NumeroDocumento != null
                        && item.NumeroDocumento.ToUpper() == numeroDocumentoNormalizado,
                    cancellationToken);

            if (documentoExiste)
            {
                return BadRequest(new { mensagem = "Ja existe uma pessoa cadastrada com este numero de Bilhete de Identidade." });
            }

            var formacaoAcademicaNaoInformadaId = await ObterFormacaoAcademicaNaoInformadaIdAsync(cancellationToken);
            var formacaoReligiosaNaoInformadaId = await ObterFormacaoReligiosaNaoInformadaIdAsync(cancellationToken);
            var formacaoAcademicaId = dto.FormacaoAcademicaId is > 0
                ? dto.FormacaoAcademicaId.Value
                : formacaoAcademicaNaoInformadaId;
            var formacaoReligiosaId = dto.FormacaoReligiosaId is > 0
                ? dto.FormacaoReligiosaId.Value
                : formacaoReligiosaNaoInformadaId;
            var nacionalidade = await ObterPaisNomeAsync(dto.PaisId, dto.Nacionalidade, cancellationToken);

            if (EhServo(tipoPessoa) && (formacaoAcademicaId == formacaoAcademicaNaoInformadaId || formacaoReligiosaId == formacaoReligiosaNaoInformadaId))
            {
                return BadRequest(new { mensagem = "Para Servo, informe a formação académica e a formação religiosa." });
            }

            if (EhServo(tipoPessoa) && !AnoInicioMinisterioValido(dto.AnoInicioMinisterio))
            {
                return BadRequest(new { mensagem = "Para Servo, informe um ano de início do ministério válido." });
            }

            var estruturaIgrejaId = dto.EstruturaIgrejaId.HasValue && dto.EstruturaIgrejaId.Value > 0
                ? dto.EstruturaIgrejaId
                : null;
            if (!EscopoPermitePessoa(dto.ComunidadeId, estruturaIgrejaId))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { mensagem = "Não tem permissão para atualizar pessoas fora do seu escopo." });
            }

            pessoa.AlterarCadastro(
                dto.Nome,
                dto.TipoPessoaId,
                dto.ComunidadeId,
                dto.FuncaoId,
                estruturaIgrejaId,
                dto.MunicipioId,
                dto.PaisId,
                dto.Bairro,
                dto.Rua,
                numeroDocumentoNormalizado,
                dto.DataNascimento,
                dto.AnoInicioMinisterio,
                nacionalidade,
                dto.GeneroId,
                dto.EstadoCivilId,
                dto.Telefone,
                dto.Email,
                formacaoAcademicaId,
                formacaoReligiosaId,
                dto.FormacaoAcademica,
                dto.FormacaoReligiosa);

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Ok(pessoa);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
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

        var scope = User.GetTenantScope();
        var pessoa = await _dbContext.Pessoas
            .Where(item =>
                item.Id == id
                && (!scope.ComunidadeId.HasValue || item.ComunidadeId == scope.ComunidadeId.Value)
                && (!scope.EstruturaIgrejaId.HasValue || item.EstruturaIgrejaId == scope.EstruturaIgrejaId.Value))
            .SingleOrDefaultAsync(cancellationToken);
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

    private async Task<int> ObterFormacaoAcademicaNaoInformadaIdAsync(CancellationToken cancellationToken)
    {
        var id = await _dbContext.FormacoesAcademicas
            .Where(item => item.Nome == "NÃO INFORMADO")
            .Select(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (id > 0)
        {
            return id;
        }

        var formacao = new FormacaoAcademica("NÃO INFORMADO", "Formação académica não informada.");
        _dbContext.FormacoesAcademicas.Add(formacao);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return formacao.Id;
    }

    private async Task<int> ObterFormacaoReligiosaNaoInformadaIdAsync(CancellationToken cancellationToken)
    {
        var id = await _dbContext.FormacoesReligiosas
            .Where(item => item.Nome == "NÃO INFORMADO")
            .Select(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (id > 0)
        {
            return id;
        }

        var formacao = new FormacaoReligiosa("NÃO INFORMADO", "Formação religiosa não informada.");
        _dbContext.FormacoesReligiosas.Add(formacao);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return formacao.Id;
    }

    private static bool EhServo(TipoPessoa tipoPessoa)
    {
        return tipoPessoa.Nome.Contains("SERVO", StringComparison.OrdinalIgnoreCase);
    }

    private static bool AnoInicioMinisterioValido(int? anoInicioMinisterio)
    {
        var anoAtual = DateTime.UtcNow.AddHours(1).Year;
        return anoInicioMinisterio is >= 1900 && anoInicioMinisterio <= anoAtual;
    }

    private async Task<string?> ObterPaisNomeAsync(int? paisId, string? paisFallback, CancellationToken cancellationToken)
    {
        if (paisId is null or <= 0)
        {
            return paisFallback;
        }

        var pais = await _dbContext.Paises
            .Where(item => item.IdPais == paisId.Value)
            .Select(item => item.PaisNome)
            .SingleOrDefaultAsync(cancellationToken);

        if (pais is null)
        {
            throw new InvalidOperationException("País inválido.");
        }

        return pais;
    }

    private bool EscopoPermitePessoa(int comunidadeId, int? estruturaIgrejaId)
    {
        var scope = User.GetTenantScope();
        if (scope.ComunidadeId.HasValue && comunidadeId != scope.ComunidadeId.Value)
        {
            return false;
        }

        if (scope.EstruturaIgrejaId.HasValue && estruturaIgrejaId != scope.EstruturaIgrejaId.Value)
        {
            return false;
        }

        return true;
    }
}

public sealed record PessoaListaDto(
    int Id,
    string Nome,
    string? NumeroDocumento,
    int TipoPessoaId,
    int? FuncaoId,
    int ComunidadeId,
    int? EstruturaIgrejaId,
    int? MunicipioId,
    int? PaisId,
    string? Bairro,
    string? Rua,
    string? Nacionalidade,
    DateOnly? DataNascimento,
    int? AnoInicioMinisterio,
    int GeneroId,
    int EstadoCivilId,
    string? Telefone,
    string? Email,
    int? FormacaoAcademicaId,
    int? FormacaoReligiosaId,
    string? FotoUrl,
    bool IsActive,
    DateTime DataCriacao);
