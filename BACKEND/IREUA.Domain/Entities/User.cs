using Microsoft.AspNetCore.Identity;

namespace IREUA.Domain.Entities;

public sealed class User : IdentityUser<Guid>
{
    public string NomeCompleto { get; private set; } = string.Empty;
    public DateTime DataCriacao { get; private set; }
    public bool Ativo { get; private set; }

    private User()
    {
    }

    public User(string userName, string email, string nomeCompleto)
    {
        Id = Guid.NewGuid();
        UserName = userName;
        Email = email;
        NomeCompleto = nomeCompleto;
        DataCriacao = DateTime.UtcNow;
        Ativo = true;
    }

    public void AtualizarPerfil(string nomeCompleto, string? email)
    {
        if (string.IsNullOrWhiteSpace(nomeCompleto))
        {
            throw new ArgumentException("Nome completo e obrigatorio.", nameof(nomeCompleto));
        }

        NomeCompleto = nomeCompleto.Trim();

        if (!string.IsNullOrWhiteSpace(email))
        {
            Email = email.Trim();
            NormalizedEmail = Email.ToUpperInvariant();
        }
    }

    public void Ativar()
    {
        Ativo = true;
    }

    public void Desativar()
    {
        Ativo = false;
    }
}
