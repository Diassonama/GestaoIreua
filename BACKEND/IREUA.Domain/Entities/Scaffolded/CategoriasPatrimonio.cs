using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class CategoriasPatrimonio
{
    public int Id { get; private set; }

    public string Nome { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public virtual ICollection<ModelosEquipamento> ModelosEquipamentos { get; private set; } = new List<ModelosEquipamento>();

    private CategoriasPatrimonio()
    {
    }

    public CategoriasPatrimonio(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da categoria de patrimonio e obrigatorio.", nameof(nome));
        }

        Nome = nome.Trim().ToUpperInvariant();
        IsActive = true;
        DataCriacao = DateTime.UtcNow;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da categoria de patrimonio e obrigatorio.", nameof(nome));
        }

        Nome = nome.Trim().ToUpperInvariant();
    }

    public void Ativar() => IsActive = true;

    public void Desativar() => IsActive = false;
}
