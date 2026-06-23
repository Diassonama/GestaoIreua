using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Profile
{
    public int Id { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public DateTime? CreatedAt { get; private set; }

    public virtual ICollection<User> Users { get; private set; } = new List<User>();

    public virtual ICollection<Menu> Menus { get; private set; } = new List<Menu>();

    private Profile()
    {
    }

    public Profile(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("O nome do perfil e obrigatorio.", nameof(name));

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    public void Alterar(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("O nome do perfil e obrigatorio.", nameof(name));
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
