namespace IREUA.Application.Common.DTOs;

public sealed record CriarMenuDto(
    string Title,
    int Order,
    int? ParentId,
    string? Icon,
    string? Route
);