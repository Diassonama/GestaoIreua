using System;
using System.Collections.Generic;

namespace IREUA.Domain.Entities.Scaffolded;

public partial class Menu
{
    public int Id { get; private set; }

    public int? ParentId { get; private set; }

    public string Title { get; private set; } = null!;

    public string? Icon { get; private set; }

    public string? Route { get; private set; }

    public int Order { get; private set; }

    public bool IsActive { get; private set; }

    public virtual ICollection<Menu> InverseParent { get; private set; } = new List<Menu>();

    public virtual Menu? Parent { get; private set; }

    public virtual ICollection<Profile> Profiles { get; private set; } = new List<Profile>();

    private Menu()
    {
    }

    public Menu(string title, int order, int? parentId = null, string? icon = null, string? route = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("O titulo do menu e obrigatorio.", nameof(title));
        }

        if (order < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(order));
        }

        if (parentId.HasValue && parentId.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(parentId));
        }

        Title = title.Trim();
        Order = order;
        ParentId = parentId;
        Icon = string.IsNullOrWhiteSpace(icon) ? null : icon.Trim();
        Route = string.IsNullOrWhiteSpace(route) ? null : route.Trim();
        IsActive = true;
    }

    public void Alterar(string title, int order, int? parentId, string? icon, string? route)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("O titulo do menu e obrigatorio.", nameof(title));
        }

        if (order < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(order));
        }

        if (parentId.HasValue && parentId.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(parentId));
        }

        Title = title.Trim();
        Order = order;
        ParentId = parentId;
        Icon = string.IsNullOrWhiteSpace(icon) ? null : icon.Trim();
        Route = string.IsNullOrWhiteSpace(route) ? null : route.Trim();
    }

    public void Ativar() => IsActive = true;

    public void Desativar() => IsActive = false;
}
