using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/AnexosMinistro")]
public sealed class AnexosMinistroController : LegacyCrudController<AnexosMinistro>
{
    private readonly IMediator _mediator;
    private readonly IWebHostEnvironment _environment;

    public AnexosMinistroController(IMediator mediator, IWebHostEnvironment environment) : base(mediator)
    {
        _mediator = mediator;
        _environment = environment;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] AnexosMinistro entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }


    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarAnexoMinistroDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new AnexosMinistro(dto.PessoaId, dto.TipoDocumentoId, dto.ArquivoUrl, dto.Instituicao, dto.NumeroDocumento, dto.AnoConclusao);
            var created = await _mediator.Send(new CreateCommand<AnexosMinistro>(entity), cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPost("upload")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Upload([FromForm] IFormFile arquivo, CancellationToken cancellationToken)
    {
        if (arquivo is null || arquivo.Length == 0)
        {
            return BadRequest(new { mensagem = "Selecione um ficheiro para enviar." });
        }

        if (arquivo.Length > 10 * 1024 * 1024)
        {
            return BadRequest(new { mensagem = "O ficheiro deve ter no maximo 10 MB." });
        }

        var extensoesPermitidas = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf",
            ".doc",
            ".docx",
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        var extensao = Path.GetExtension(arquivo.FileName);
        if (!extensoesPermitidas.Contains(extensao))
        {
            return BadRequest(new { mensagem = "O ficheiro deve ser PDF, Word, JPG, PNG ou WEBP." });
        }

        var contentTypeProvider = new FileExtensionContentTypeProvider();
        if (!contentTypeProvider.TryGetContentType(arquivo.FileName, out _))
        {
            return BadRequest(new { mensagem = "Tipo de ficheiro nao reconhecido." });
        }

        var webRoot = _environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
        {
            webRoot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        }

        var pasta = Path.Combine(webRoot, "uploads", "anexos-ministro");
        Directory.CreateDirectory(pasta);

        var nomeFicheiro = $"anexo-{Guid.NewGuid():N}{extensao.ToLowerInvariant()}";
        var caminho = Path.Combine(pasta, nomeFicheiro);

        await using (var stream = System.IO.File.Create(caminho))
        {
            await arquivo.CopyToAsync(stream, cancellationToken);
        }

        return Ok(new { arquivoUrl = $"/uploads/anexos-ministro/{nomeFicheiro}" });
    }
}
