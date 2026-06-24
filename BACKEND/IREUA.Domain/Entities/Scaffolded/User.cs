using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class User
{
    public int Id { get; private set; }

    public int ProfileId { get; private set; }

    public string Name { get; private set; } = null!;

    public string Email { get; private set; } = null!;

    public string PasswordHash { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public DateTime? CreatedAt { get; private set; }

    public int? ComunidadeId { get; private set; }

    public int? EstruturaIgrejaId { get; private set; }

    public bool ForcarMudarSenha { get; private set; }

    public virtual Comunidade? Comunidade { get; private set; }

    public virtual EstruturasIgreja? EstruturaIgreja { get; private set; }

    public virtual ICollection<LogsAuditorium> LogsAuditoria { get; private set; } = new List<LogsAuditorium>();

    public virtual Profile Profile { get; private set; } = null!;

    public virtual ICollection<TransacoesFinanceira> TransacoesFinanceiras { get; private set; } = new List<TransacoesFinanceira>();

    private User()
    {
    }

    public User(int profileId, string name, string email, string passwordHash, int? comunidadeId = null, int? estruturaIgrejaId = null, bool forcarMudarSenha = false)
    {
        if (profileId <= 0) throw new ArgumentOutOfRangeException(nameof(profileId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("O nome do utilizador e obrigatorio.", nameof(name));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("O email do utilizador e obrigatorio.", nameof(email));
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("A senha do utilizador e obrigatoria.", nameof(passwordHash));
        if (comunidadeId is <= 0) throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        if (estruturaIgrejaId is <= 0) throw new ArgumentOutOfRangeException(nameof(estruturaIgrejaId));

        ProfileId = profileId;
        Name = name.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        ComunidadeId = comunidadeId;
        EstruturaIgrejaId = estruturaIgrejaId;
        ForcarMudarSenha = forcarMudarSenha;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Ativar() => IsActive = true;

    public void Desativar() => IsActive = false;

    public void AlterarDados(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("O nome do utilizador e obrigatorio.", nameof(name));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("O email do utilizador e obrigatorio.", nameof(email));

        Name = name.Trim();
        Email = email.Trim().ToLowerInvariant();
    }

    public void AlterarProfile(int profileId)
    {
        if (profileId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(profileId));
        }

        ProfileId = profileId;
    }

    public void AlterarEscopo(int? comunidadeId, int? estruturaIgrejaId)
    {
        if (comunidadeId is <= 0) throw new ArgumentOutOfRangeException(nameof(comunidadeId));
        if (estruturaIgrejaId is <= 0) throw new ArgumentOutOfRangeException(nameof(estruturaIgrejaId));

        ComunidadeId = comunidadeId;
        EstruturaIgrejaId = estruturaIgrejaId;
    }

    public void DefinirForcarMudarSenha(bool forcarMudarSenha)
    {
        ForcarMudarSenha = forcarMudarSenha;
    }

    public void DefinirPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("A password hash e obrigatoria.", nameof(passwordHash));
        }

        PasswordHash = passwordHash.Trim();
    }
}
