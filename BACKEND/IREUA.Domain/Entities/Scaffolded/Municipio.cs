using System;
using System.Collections.Generic;

using System.Text.Json.Serialization;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Municipio
{
    public int ProvinciaId { get; private set; }

    public int Id { get; private set; }

    public string? Municipio1 { get; private set; }

    public DateOnly? DataRegisto { get; private set; }

    public int? Status { get; private set; }

    public int? IdUsuario { get; private set; }

    [JsonIgnore]
    public virtual ICollection<Comunidade> Comunidades { get; private set; } = new List<Comunidade>();

    [JsonIgnore]
    public virtual ICollection<Endereco> Enderecos { get; private set; } = new List<Endereco>();

    [JsonIgnore]
    public virtual ICollection<EstruturasIgreja> EstruturasIgrejas { get; private set; } = new List<EstruturasIgreja>();

    public virtual Provincia Provincia { get; private set; } = null!;

    private Municipio()
    {
    }

    public Municipio(int provinciaId, string nome)
    {
        if (provinciaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(provinciaId));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do municipio e obrigatorio.", nameof(nome));
        }

        ProvinciaId = provinciaId;
        Municipio1 = nome.Trim().ToUpperInvariant();
        DataRegisto = DateOnly.FromDateTime(DateTime.UtcNow);
        Status = 1;
    }

    public Municipio(int id, int provinciaId, string nome) : this(provinciaId, nome)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        Id = id;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do municipio e obrigatorio.", nameof(nome));
        }

        Municipio1 = nome.Trim().ToUpperInvariant();
    }

    public void AlterarProvincia(int provinciaId)
    {
        if (provinciaId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(provinciaId));
        }

        ProvinciaId = provinciaId;
    }

    public void DefinirStatus(int? status)
    {
        Status = status;
    }
}
