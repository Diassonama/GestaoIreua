namespace IREUA.Application.Common.DTOs;

public sealed record CriarAgendaEventoDto(
    string Titulo,
    string Descricao,
    DateTime DataInicio,
    DateTime DataTermino,
    string Localizacao,
    string TipoEvento,
    int? ComunidadeId
);