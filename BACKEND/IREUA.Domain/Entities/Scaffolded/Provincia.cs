using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Provincia
{
    public int Id { get; private set; }

    public string? Provincia1 { get; private set; }

    public int RegiaoId { get; private set; }

    public DateOnly? DataRegisto { get; private set; }

    public int? Status { get; private set; }

    public int? IdUsuario { get; private set; }

    [JsonIgnore]
    public virtual ICollection<Municipio> Municipios { get; private set; } = new List<Municipio>();

    private Provincia()
    {
    }

    public Provincia(int regiaoId, string nome)
    {
        if (regiaoId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(regiaoId));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da provincia e obrigatorio.", nameof(nome));
        }

        RegiaoId = regiaoId;
        Provincia1 = nome.Trim().ToUpperInvariant();
        DataRegisto = DateOnly.FromDateTime(DateTime.UtcNow);
        Status = 1;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da provincia e obrigatorio.", nameof(nome));
        }

        Provincia1 = nome.Trim().ToUpperInvariant();
    }

    public void AlterarRegiao(int regiaoId)
    {
        if (regiaoId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(regiaoId));
        }

        RegiaoId = regiaoId;
    }

    public void DefinirStatus(int? status)
    {
        Status = status;
    }
}
