namespace IREUA.Application.Common.DTOs;

public sealed record MovimentosFinanceirosResultadoDto(
    IReadOnlyList<MovimentoFinanceiroDto> Registos,
    int TotalRegistos,
    int Pagina,
    int TamanhoPagina
);
