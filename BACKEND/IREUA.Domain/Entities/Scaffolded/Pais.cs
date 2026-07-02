using System.Text.Json.Serialization;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Pais
{
    public int IdPais { get; private set; }

    public string? PaisNome { get; private set; }

    public string? Nacionalidade { get; private set; }

    public string? Sigla { get; private set; }

    [JsonIgnore]
    public virtual ICollection<Pessoa> Pessoas { get; private set; } = new List<Pessoa>();

    private Pais()
    {
    }
}
