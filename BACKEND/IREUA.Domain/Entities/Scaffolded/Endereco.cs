using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Endereco
{
    public int Id { get; private set; }

    public int MunicipioId { get; private set; }

    public string Bairro { get; private set; } = null!;

    public string? Rua { get; private set; }

    public virtual Municipio Municipio { get; private set; } = null!;

    private Endereco()
    {
    }

    public Endereco(int municipioId, string bairro, string? rua = null)
    {
        if (municipioId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(municipioId));
        }

        if (string.IsNullOrWhiteSpace(bairro))
        {
            throw new ArgumentException("O bairro do endereco e obrigatorio.", nameof(bairro));
        }

        MunicipioId = municipioId;
        Bairro = bairro.Trim();
        Rua = string.IsNullOrWhiteSpace(rua) ? null : rua.Trim();
    }

    public void Alterar(int municipioId, string bairro, string? rua)
    {
        if (municipioId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(municipioId));
        }

        if (string.IsNullOrWhiteSpace(bairro))
        {
            throw new ArgumentException("O bairro do endereco e obrigatorio.", nameof(bairro));
        }

        MunicipioId = municipioId;
        Bairro = bairro.Trim();
        Rua = string.IsNullOrWhiteSpace(rua) ? null : rua.Trim();
    }
}
