namespace IREUA.Application.Common.DTOs;

public sealed record CriarPessoaMinistroDto(
    string Nome,
    int TipoPessoaId,
    int? FuncaoId,
    int ComunidadeId,
    int? EstruturaIgrejaId, 
    string NumeroDocumento,
    DateOnly? DataNascimento,
    int GeneroId,
    int EstadoCivilId,
    string? FormacaoAcademica,
    string? FormacaoReligiosa,
    int? FormacaoAcademicaId,
    int? FormacaoReligiosaId
   /*  string? LocalNomeacao,
    DateOnly DataNomeacao,
    string? Oficiante,
    string? Observacoes */
);
