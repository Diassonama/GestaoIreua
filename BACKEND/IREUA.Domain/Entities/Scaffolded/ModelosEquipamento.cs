using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class ModelosEquipamento
{
    public int Id { get; private set; }

    public int CategoriaId { get; private set; }

    public string Marca { get; private set; } = null!;

    public string NomeModelo { get; private set; } = null!;

    public string? EspecificacoesTecnicas { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public virtual CategoriasPatrimonio Categoria { get; private set; } = null!;

    public virtual ICollection<Patrimonio> Patrimonios { get; private set; } = new List<Patrimonio>();

    private ModelosEquipamento()
    {
    }

    public ModelosEquipamento(int categoriaId, string marca, string nomeModelo, string? especificacoesTecnicas = null)
    {
        if (categoriaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(categoriaId));
        }

        if (string.IsNullOrWhiteSpace(marca))
        {
            throw new ArgumentException("A marca do modelo de equipamento e obrigatoria.", nameof(marca));
        }

        if (string.IsNullOrWhiteSpace(nomeModelo))
        {
            throw new ArgumentException("O nome do modelo de equipamento e obrigatorio.", nameof(nomeModelo));
        }

        CategoriaId = categoriaId;
        Marca = marca.Trim().ToUpperInvariant();
        NomeModelo = nomeModelo.Trim().ToUpperInvariant();
        EspecificacoesTecnicas = string.IsNullOrWhiteSpace(especificacoesTecnicas) ? null : especificacoesTecnicas.Trim();
        DataCriacao = DateTime.UtcNow;
    }

    public void Alterar(string marca, string nomeModelo, string? especificacoesTecnicas)
    {
        if (string.IsNullOrWhiteSpace(marca))
        {
            throw new ArgumentException("A marca do modelo de equipamento e obrigatoria.", nameof(marca));
        }

        if (string.IsNullOrWhiteSpace(nomeModelo))
        {
            throw new ArgumentException("O nome do modelo de equipamento e obrigatorio.", nameof(nomeModelo));
        }

        Marca = marca.Trim().ToUpperInvariant();
        NomeModelo = nomeModelo.Trim().ToUpperInvariant();
        EspecificacoesTecnicas = string.IsNullOrWhiteSpace(especificacoesTecnicas) ? null : especificacoesTecnicas.Trim();
    }

    public void AlterarCategoria(int categoriaId)
    {
        if (categoriaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(categoriaId));
        }

        CategoriaId = categoriaId;
    }
}
