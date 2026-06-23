using IREUA.Domain.Entities.Scaffolded;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace IREUA.Infrastructure.Persistence.Legacy;

public sealed class LegacyAdminSeeder
{
    private readonly IREUADbContext _dbContext;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LegacyAdminSeeder> _logger;
    private readonly PasswordHasher<User> _passwordHasher;

    public LegacyAdminSeeder(
        IREUADbContext dbContext,
        IConfiguration configuration,
        ILogger<LegacyAdminSeeder> logger)
    {
        _dbContext = dbContext;
        _configuration = configuration;
        _logger = logger;
        _passwordHasher = new PasswordHasher<User>();
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var profileName = _configuration["Seed:AdminProfileName"] ?? "Administrador";
        var adminName = _configuration["Seed:AdminName"] ?? "Administrador";
        var adminEmail = _configuration["Seed:AdminEmail"] ?? "admin@ireua.local";
        var adminPassword = _configuration["Seed:AdminPassword"] ?? "Alterar@1234";

        var profile = await _dbContext.Profiles
            .FirstOrDefaultAsync(
                p => p.Name.ToLower() == profileName.ToLower(),
                cancellationToken);

        if (profile is null)
        {
            profile = new Profile(profileName, "Perfil administrador criado automaticamente.");

            _dbContext.Profiles.Add(profile);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Perfil administrador legado criado: {ProfileName}", profileName);
        }

        var menus = await SeedMenusAsync(cancellationToken);
        await _dbContext.Entry(profile).Collection(p => p.Menus).LoadAsync(cancellationToken);

        var missingMenus = menus
            .Where(menu => profile.Menus.All(profileMenu => profileMenu.Id != menu.Id))
            .ToList();

        if (missingMenus.Count > 0)
        {
            foreach (var menu in missingMenus)
            {
                profile.Menus.Add(menu);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation(
                "Acesso total concedido ao perfil administrador em {MenuCount} menus.",
                missingMenus.Count);
        }

        var existingUser = await _dbContext.Users
            .FirstOrDefaultAsync(
                u => u.Email.ToLower() == adminEmail.ToLower(),
                cancellationToken);

        if (existingUser is null)
        {
            var user = new User(profile.Id, adminName, adminEmail, "TEMP_HASH", null, null, false);

            var hashedPassword = _passwordHasher.HashPassword(user, adminPassword);
            user.DefinirPasswordHash(hashedPassword);

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Utilizador administrador legado criado: {AdminEmail}", adminEmail);
            return;
        }

        var updated = false;

        if (!existingUser.IsActive)
        {
            existingUser.Ativar();
            updated = true;
        }

        if (existingUser.ProfileId != profile.Id)
        {
            existingUser.AlterarProfile(profile.Id);
            updated = true;
        }

        if (updated)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Utilizador administrador legado atualizado: {AdminEmail}", adminEmail);
        }
    }

    private async Task<IReadOnlyList<Menu>> SeedMenusAsync(CancellationToken cancellationToken)
    {
        var definitions = new[]
        {
            new MenuSeed("Dashboard", "/dashboard", "DashboardOutlined", 1),
            new MenuSeed("Caixa", "/financeiro/caixa", "AccountBalanceWalletOutlined", 2),
            new MenuSeed("Movimentos", "/financeiro/movimentos", "ReceiptLongOutlined", 3),
            new MenuSeed("Dívidas", "/financeiro/dividas", "MoneyOffOutlined", 4),
            new MenuSeed("Pagamento de cotas", "/financeiro/cotas/pagar", "PaymentsOutlined", 5),
            new MenuSeed("Documentos", "/documentos", "DescriptionOutlined", 6),
            new MenuSeed("Comunidades", "/comunidades", "ChurchOutlined", 7),
            new MenuSeed("Pessoas", "/pessoas", "PeopleOutline", 8),
            new MenuSeed("Estruturas", "/estruturas", "AccountTreeOutlined", 9),
            new MenuSeed("Funções", "/funcoes", "BadgeOutlined", 10),
            new MenuSeed("Tipos de pessoa", "/tipos-pessoa", "PersonOutline", 11),
            new MenuSeed("Gêneros", "/generos", "WcOutlined", 12),
            new MenuSeed("Estados civis", "/estados-civis", "HomeWorkOutlined", 13),
            new MenuSeed("Endereços", "/enderecos", "LocationOnOutlined", 14),
            new MenuSeed("Contactos", "/contactos", "PhoneOutlined", 15),
            new MenuSeed("Visitantes", "/visitantes", "RecentActorsOutlined", 16),
            new MenuSeed("Anexos", "/anexos-ministro", "AttachFileOutlined", 17),
            new MenuSeed("Tipos de anexos", "/tipos-documentos-anexo", "DescriptionOutlined", 18),
            new MenuSeed("Auditoria", "/logs-auditoria", "HistoryOutlined", 19),
            new MenuSeed("Templates", "/templates-documento", "TextSnippetOutlined", 20),
            new MenuSeed("Preços de documentos", "/precos-documento", "PriceChangeOutlined", 21),
            new MenuSeed("Menus", "/menus", "MenuOutlined", 22),
            new MenuSeed("Perfis", "/perfis", "AdminPanelSettingsOutlined", 23),
            new MenuSeed("Permissões", "/permissoes", "SecurityOutlined", 24),
            new MenuSeed("Relatórios", "/relatorios", "BarChartOutlined", 25),
            new MenuSeed("Configurações", "/configuracoes", "SettingsOutlined", 26),
        };

        var menus = new List<Menu>();

        foreach (var definition in definitions)
        {
            var menu = await _dbContext.Menus
                .FirstOrDefaultAsync(
                    item => item.Route != null && item.Route.ToLower() == definition.Route.ToLower(),
                    cancellationToken);

            if (menu is null)
            {
                menu = new Menu(definition.Title, definition.Order, icon: definition.Icon, route: definition.Route);
                _dbContext.Menus.Add(menu);
                menus.Add(menu);
                continue;
            }

            menu.Alterar(definition.Title, definition.Order, menu.ParentId, definition.Icon, definition.Route);
            menu.Ativar();
            menus.Add(menu);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return menus;
    }

    private sealed record MenuSeed(string Title, string Route, string Icon, int Order);
}
