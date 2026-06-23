using IREUA.Application.Common.CRUD;
using IREUA.Application.Common.DTOs;
using IREUA.Application.Abstractions.Persistence;
using IREUA.Domain.Entities.Scaffolded;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.WebAPI.Controllers.Crud;

[Route("api/ConfiguracaoSistema")]
public sealed class ConfiguracaoSistemaController : LegacyCrudController<ConfiguracaoSistema>
{
    private readonly IMediator _mediator;
    private readonly IConfiguracaoService _configuracaoService;

    public ConfiguracaoSistemaController(IMediator mediator, IConfiguracaoService configuracaoService) : base(mediator)
    {
        _mediator = mediator;
        _configuracaoService = configuracaoService;
    }

    [NonAction]
    public override Task<IActionResult> Create([FromBody] ConfiguracaoSistema entity, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Use o endpoint cadastrar com DTO.");
    }

    [HttpPost("cadastrar")]
    public async Task<IActionResult> Cadastrar([FromBody] CriarConfiguracaoSistemaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var entity = new ConfiguracaoSistema(
                dto.AnoExercicio,
                dto.RegistosPorPagina,
                dto.TipoReciboPadrao,
                dto.ValorCotaMensalPadrao,
                dto.DiaVencimentoCota);

                        var created = await _configuracaoService.CadastrarConfiguracaoSistemaAsync(entity, cancellationToken);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
