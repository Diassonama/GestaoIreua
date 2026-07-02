namespace IREUA.Application.Common.DTOs;

public sealed record CriarPessoaMinistroDto(
    string Nome,
    int TipoPessoaId,
    int? FuncaoId,
    int ComunidadeId,
    int? EstruturaIgrejaId, 
    int? MunicipioId,
    int? PaisId,
    string? Bairro,
    string? Rua,
    string NumeroDocumento,
    string? Nacionalidade,
    DateOnly? DataNascimento,
    int? AnoInicioMinisterio,
    int GeneroId,
    int EstadoCivilId,
    string? Telefone,
    string? Email,
    string? FormacaoAcademica,
    string? FormacaoReligiosa,
    int? FormacaoAcademicaId,
    int? FormacaoReligiosaId
   /*  string? LocalNomeacao,
    DateOnly DataNomeacao,
    string? Oficiante,
    string? Observacoes */
);
