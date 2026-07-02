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
        await EnsureReportColumnsAsync(cancellationToken);
        await EnsureFormacaoTablesAsync(cancellationToken);
        await EnsureDocumentTemplatesAsync(cancellationToken);

        var profileName = _configuration["Seed:AdminProfileName"] ?? "Administrador";
        var adminName = _configuration["Seed:AdminName"] ?? "Administrador";
        var adminEmail = _configuration["Seed:AdminEmail"] ?? "admin@ireua.local";
        var adminPassword = _configuration["Seed:AdminPassword"] ?? "Alterar@1234";

        var profile = await _dbContext.Profiles
            .FirstOrDefaultAsync(
                p => p.Name.ToLower() == profileName.ToLower(),
                cancellationToken);

        var profileCreated = false;
        if (profile is null)
        {
            profile = new Profile(profileName, "Perfil administrador criado automaticamente.");

            _dbContext.Profiles.Add(profile);
            await _dbContext.SaveChangesAsync(cancellationToken);
            profileCreated = true;
            _logger.LogInformation("Perfil administrador legado criado: {ProfileName}", profileName);
        }

        var menus = await SeedMenusAsync(cancellationToken);
        await _dbContext.Entry(profile).Collection(p => p.Menus).LoadAsync(cancellationToken);

        if (profileCreated)
        {
            foreach (var menu in menus)
            {
                profile.Menus.Add(menu);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation(
                "Acesso inicial concedido ao perfil administrador em {MenuCount} menus.",
                menus.Count);
        }
        else
        {
            var novosMenus = menus
                .Where(menu => profile.Menus.All(profileMenu => profileMenu.Id != menu.Id))
                .ToList();

            if (novosMenus.Count > 0)
            {
                foreach (var menu in novosMenus)
                {
                    profile.Menus.Add(menu);
                }

                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation(
                    "Acesso a {MenuCount} novos menus concedido ao perfil administrador.",
                    novosMenus.Count);
            }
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

    private async Task EnsureReportColumnsAsync(CancellationToken cancellationToken)
    {
        var sql = """
            IF COL_LENGTH('dbo.Pessoas', 'FormacaoAcademica') IS NULL
                ALTER TABLE dbo.Pessoas ADD FormacaoAcademica VARCHAR(150) NULL;

            IF COL_LENGTH('dbo.Pessoas', 'FormacaoReligiosa') IS NULL
                ALTER TABLE dbo.Pessoas ADD FormacaoReligiosa VARCHAR(150) NULL;

            IF COL_LENGTH('dbo.Pessoas', 'Nacionalidade') IS NULL
                ALTER TABLE dbo.Pessoas ADD Nacionalidade VARCHAR(100) NULL;

            IF COL_LENGTH('dbo.Pessoas', 'AnoInicioMinisterio') IS NULL
                ALTER TABLE dbo.Pessoas ADD AnoInicioMinisterio INT NULL;

            IF COL_LENGTH('dbo.Pessoas', 'Naturalidade') IS NOT NULL
                ALTER TABLE dbo.Pessoas DROP COLUMN Naturalidade;

            IF COL_LENGTH('dbo.Pessoas', 'PaisId') IS NULL
                ALTER TABLE dbo.Pessoas ADD PaisId INT NULL;

            IF OBJECT_ID('dbo.Pais', 'U') IS NOT NULL
            BEGIN
                EXEC('UPDATE p
                    SET PaisId = pais.IdPais
                    FROM dbo.Pessoas p
                    INNER JOIN dbo.Pais pais
                        ON UPPER(LTRIM(RTRIM(p.Nacionalidade))) = UPPER(LTRIM(RTRIM(pais.Nacionalidade)))
                    WHERE p.PaisId IS NULL
                        AND p.Nacionalidade IS NOT NULL');

                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Pessoas_PaisId' AND object_id = OBJECT_ID('dbo.Pessoas'))
                    EXEC('CREATE INDEX IX_Pessoas_PaisId ON dbo.Pessoas(PaisId)');

                IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Pessoas_Pais')
                    EXEC('ALTER TABLE dbo.Pessoas WITH CHECK ADD CONSTRAINT FK_Pessoas_Pais FOREIGN KEY(PaisId) REFERENCES dbo.Pais(IdPais)');
            END;

            IF COL_LENGTH('dbo.Comunidades', 'NumeroEstimadoFieis') IS NULL
                ALTER TABLE dbo.Comunidades ADD NumeroEstimadoFieis INT NULL;

            IF COL_LENGTH('dbo.Comunidades', 'NumeroHomens') IS NULL
                ALTER TABLE dbo.Comunidades ADD NumeroHomens INT NULL;

            IF COL_LENGTH('dbo.Comunidades', 'NumeroMulheres') IS NULL
                ALTER TABLE dbo.Comunidades ADD NumeroMulheres INT NULL;

            IF COL_LENGTH('dbo.Comunidades', 'NumeroJovens') IS NULL
                ALTER TABLE dbo.Comunidades ADD NumeroJovens INT NULL;

            IF COL_LENGTH('dbo.Comunidades', 'NumeroCriancas') IS NULL
                ALTER TABLE dbo.Comunidades ADD NumeroCriancas INT NULL;

            IF COL_LENGTH('dbo.Comunidades', 'ResponsavelProvincial') IS NULL
                ALTER TABLE dbo.Comunidades ADD ResponsavelProvincial VARCHAR(150) NULL;

            IF COL_LENGTH('dbo.Comunidades', 'ResponsavelMunicipal') IS NULL
                ALTER TABLE dbo.Comunidades ADD ResponsavelMunicipal VARCHAR(150) NULL;

            IF COL_LENGTH('dbo.Comunidades', 'ResponsavelLocal') IS NULL
                ALTER TABLE dbo.Comunidades ADD ResponsavelLocal VARCHAR(150) NULL;

            IF COL_LENGTH('dbo.EstruturasIgreja', 'NumeroEstimadoFieis') IS NULL
                ALTER TABLE dbo.EstruturasIgreja ADD NumeroEstimadoFieis INT NULL;

            IF COL_LENGTH('dbo.EstruturasIgreja', 'NumeroHomens') IS NULL
                ALTER TABLE dbo.EstruturasIgreja ADD NumeroHomens INT NULL;

            IF COL_LENGTH('dbo.EstruturasIgreja', 'NumeroMulheres') IS NULL
                ALTER TABLE dbo.EstruturasIgreja ADD NumeroMulheres INT NULL;

            IF COL_LENGTH('dbo.EstruturasIgreja', 'NumeroJovens') IS NULL
                ALTER TABLE dbo.EstruturasIgreja ADD NumeroJovens INT NULL;

            IF COL_LENGTH('dbo.EstruturasIgreja', 'NumeroCriancas') IS NULL
                ALTER TABLE dbo.EstruturasIgreja ADD NumeroCriancas INT NULL;

            IF COL_LENGTH('dbo.EstruturasIgreja', 'ResponsavelProvincial') IS NULL
                ALTER TABLE dbo.EstruturasIgreja ADD ResponsavelProvincial VARCHAR(150) NULL;

            IF COL_LENGTH('dbo.EstruturasIgreja', 'ResponsavelMunicipal') IS NULL
                ALTER TABLE dbo.EstruturasIgreja ADD ResponsavelMunicipal VARCHAR(150) NULL;

            IF COL_LENGTH('dbo.EstruturasIgreja', 'ResponsavelLocal') IS NULL
                ALTER TABLE dbo.EstruturasIgreja ADD ResponsavelLocal VARCHAR(150) NULL;
            """;

        await _dbContext.Database.ExecuteSqlRawAsync(sql, cancellationToken);
    }

    private async Task EnsureFormacaoTablesAsync(CancellationToken cancellationToken)
    {
        var sql = """
            IF OBJECT_ID('dbo.FormacaoAcademica', 'U') IS NULL
            BEGIN
                CREATE TABLE dbo.FormacaoAcademica
                (
                    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FormacaoAcademica PRIMARY KEY,
                    Nome VARCHAR(100) NOT NULL,
                    Descricao VARCHAR(255) NULL,
                    IsActive BIT NOT NULL CONSTRAINT DF_FormacaoAcademica_IsActive DEFAULT(1),
                    DataCriacao DATETIME NOT NULL CONSTRAINT DF_FormacaoAcademica_DataCriacao DEFAULT(GETDATE()),
                    CONSTRAINT UQ_FormacaoAcademica_Nome UNIQUE(Nome)
                );
            END;

            IF OBJECT_ID('dbo.FormacaoReligiosa', 'U') IS NULL
            BEGIN
                CREATE TABLE dbo.FormacaoReligiosa
                (
                    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FormacaoReligiosa PRIMARY KEY,
                    Nome VARCHAR(100) NOT NULL,
                    Descricao VARCHAR(255) NULL,
                    IsActive BIT NOT NULL CONSTRAINT DF_FormacaoReligiosa_IsActive DEFAULT(1),
                    DataCriacao DATETIME NOT NULL CONSTRAINT DF_FormacaoReligiosa_DataCriacao DEFAULT(GETDATE()),
                    CONSTRAINT UQ_FormacaoReligiosa_Nome UNIQUE(Nome)
                );
            END;

            IF NOT EXISTS (SELECT 1 FROM dbo.FormacaoAcademica WHERE Nome = 'NÃO INFORMADO')
                INSERT INTO dbo.FormacaoAcademica (Nome, Descricao) VALUES ('NÃO INFORMADO', 'Formação académica não informada.');

            IF NOT EXISTS (SELECT 1 FROM dbo.FormacaoReligiosa WHERE Nome = 'NÃO INFORMADO')
                INSERT INTO dbo.FormacaoReligiosa (Nome, Descricao) VALUES ('NÃO INFORMADO', 'Formação religiosa não informada.');

            IF COL_LENGTH('dbo.Pessoas', 'FormacaoAcademicaId') IS NULL
                ALTER TABLE dbo.Pessoas ADD FormacaoAcademicaId INT NULL;

            IF COL_LENGTH('dbo.Pessoas', 'FormacaoReligiosaId') IS NULL
                ALTER TABLE dbo.Pessoas ADD FormacaoReligiosaId INT NULL;

            DECLARE @FormacaoAcademicaNaoInformadaId INT = (SELECT TOP(1) Id FROM dbo.FormacaoAcademica WHERE Nome = 'NÃO INFORMADO');
            DECLARE @FormacaoReligiosaNaoInformadaId INT = (SELECT TOP(1) Id FROM dbo.FormacaoReligiosa WHERE Nome = 'NÃO INFORMADO');

            EXEC sp_executesql
                N'UPDATE dbo.Pessoas SET FormacaoAcademicaId = @id WHERE FormacaoAcademicaId IS NULL',
                N'@id INT',
                @FormacaoAcademicaNaoInformadaId;

            EXEC sp_executesql
                N'UPDATE dbo.Pessoas SET FormacaoReligiosaId = @id WHERE FormacaoReligiosaId IS NULL',
                N'@id INT',
                @FormacaoReligiosaNaoInformadaId;

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Pessoas_FormacaoAcademicaId' AND object_id = OBJECT_ID('dbo.Pessoas'))
                EXEC('CREATE INDEX IX_Pessoas_FormacaoAcademicaId ON dbo.Pessoas(FormacaoAcademicaId)');

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Pessoas_FormacaoReligiosaId' AND object_id = OBJECT_ID('dbo.Pessoas'))
                EXEC('CREATE INDEX IX_Pessoas_FormacaoReligiosaId ON dbo.Pessoas(FormacaoReligiosaId)');

            IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Pessoas_FormacaoAcademica')
                EXEC('ALTER TABLE dbo.Pessoas WITH CHECK ADD CONSTRAINT FK_Pessoas_FormacaoAcademica FOREIGN KEY(FormacaoAcademicaId) REFERENCES dbo.FormacaoAcademica(Id)');

            IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Pessoas_FormacaoReligiosa')
                EXEC('ALTER TABLE dbo.Pessoas WITH CHECK ADD CONSTRAINT FK_Pessoas_FormacaoReligiosa FOREIGN KEY(FormacaoReligiosaId) REFERENCES dbo.FormacaoReligiosa(Id)');
            """;

        await _dbContext.Database.ExecuteSqlRawAsync(sql, cancellationToken);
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
            new MenuSeed("Formações académicas", "/formacoes-academicas", "BadgeOutlined", 12),
            new MenuSeed("Formações religiosas", "/formacoes-religiosas", "DescriptionOutlined", 13),
            new MenuSeed("Gêneros", "/generos", "WcOutlined", 14),
            new MenuSeed("Estados civis", "/estados-civis", "HomeWorkOutlined", 15),
            new MenuSeed("Endereços", "/enderecos", "LocationOnOutlined", 16),
            new MenuSeed("Municípios", "/municipios", "LocationCityOutlined", 17),
            new MenuSeed("Contactos", "/contactos", "PhoneOutlined", 18),
            new MenuSeed("Visitantes", "/visitantes", "RecentActorsOutlined", 19),
            new MenuSeed("Anexos", "/anexos-ministro", "AttachFileOutlined", 20),
            new MenuSeed("Tipos de anexos", "/tipos-documentos-anexo", "DescriptionOutlined", 21),
            new MenuSeed("Auditoria", "/logs-auditoria", "HistoryOutlined", 22),
            new MenuSeed("Templates", "/templates-documento", "TextSnippetOutlined", 23),
            new MenuSeed("Preços de documentos", "/precos-documento", "PriceChangeOutlined", 24),
            new MenuSeed("Menus", "/menus", "MenuOutlined", 25),
            new MenuSeed("Perfis", "/perfis", "AdminPanelSettingsOutlined", 26),
            new MenuSeed("Utilizadores", "/utilizadores", "ManageAccountsOutlined", 27),
            new MenuSeed("Permissões", "/permissoes", "SecurityOutlined", 28),
            new MenuSeed("Relatórios", "/relatorios", "BarChartOutlined", 29),
            new MenuSeed("Mapas INAR", "/mapas-inar", "MapOutlined", 30),
            new MenuSeed("Configurações", "/configuracoes", "SettingsOutlined", 31),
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

    private async Task EnsureDocumentTemplatesAsync(CancellationToken cancellationToken)
    {
        var definitions = new[]
        {
            new DocumentoTemplateSeed(
                "PASSE DE IDENTIFICAÇÃO PASTORAL",
                "Este passe identifica o ministro de culto abaixo indicado como membro activo e autorizado pela I.R.E.U.A para exercer actividade pastoral no âmbito da sua comunidade ou estrutura eclesiástica.",
                "Pede-se às autoridades civis, policiais, militares e demais instituições que prestem a devida colaboração ao portador deste passe em caso de necessidade.",
                "O presente passe é pessoal, intransmissível e deve ser apresentado sempre que solicitado.",
                1500m),
            new DocumentoTemplateSeed(
                "CERTIFICADO DE APRESENTAÇÃO DE CRIANÇA",
                "Certificamos que foi realizada a apresentação da criança perante Deus e a comunidade cristã, conforme a prática da Igreja de Reavivamento Espiritual Unida de Angola.",
                "Este certificado é emitido para memória, registo e testemunho da bênção realizada em culto público.",
                "Que Deus guarde a criança e conduza a família no caminho da fé.",
                1000m),
            new DocumentoTemplateSeed(
                "FICHA DE ADESÃO DE CENTRO, MINISTÉRIO OU CONGREGAÇÃO",
                "Ficha de adesão de centros, ministérios e congregações à I.R.E.U.A.",
                "O aderente declara conhecer e aceitar os princípios, visão, missão, regulamentos internos e estrutura de liderança da Comunidade e da I.R.E.U.A.",
                "Declara ainda que as informações prestadas são verdadeiras e assume integral responsabilidade pelo seu conteúdo.",
                1500m),
            new DocumentoTemplateSeed(
                "CERTIFICADO DE CONSAGRAÇÃO DE PASTOR",
                "Certificamos que o ministro indicado foi consagrado ao ministério pastoral, ficando reconhecido para servir a Deus e à Igreja com zelo, fidelidade e responsabilidade.",
                "A consagração foi realizada sob orientação da liderança competente da I.R.E.U.A, nos termos da disciplina interna da Igreja.",
                "Que o ministério seja exercido com honra, santidade e amor ao próximo.",
                1500m),
            new DocumentoTemplateSeed(
                "CERTIFICADO DE BATISMO",
                "Certificamos que o membro indicado recebeu o batismo, assumindo publicamente a sua fé cristã e compromisso com os princípios do Evangelho.",
                "Este certificado é emitido para confirmação do acto espiritual realizado perante a Igreja.",
                "Que permaneça firme na fé e no serviço cristão.",
                1000m),
            new DocumentoTemplateSeed(
                "CERTIFICADO DE CASAMENTO",
                "Certificamos que foi celebrada bênção matrimonial perante Deus e a Igreja, em conformidade com a orientação pastoral da I.R.E.U.A.",
                "Este certificado é emitido para testemunho religioso da cerimónia realizada.",
                "Que o lar seja edificado em amor, fidelidade e temor a Deus.",
                1500m),
            new DocumentoTemplateSeed(
                "CERTIFICADO DE MEMBRO",
                "Certificamos que a pessoa indicada encontra-se vinculada à I.R.E.U.A, integrando a comunidade cristã em comunhão e serviço.",
                "Este certificado confirma o vínculo eclesiástico existente no sistema da Igreja.",
                "Que continue firme na fé e cooperante na obra de Deus.",
                1000m)
        };

        foreach (var definition in definitions)
        {
            var template = await _dbContext.TemplatesDocumentos
                .FirstOrDefaultAsync(item => item.Nome == definition.Nome, cancellationToken);

            if (template is null)
            {
                template = new TemplatesDocumento(
                    definition.Nome,
                    definition.Cabecalho,
                    definition.Garantia,
                    definition.Encerramento);
                _dbContext.TemplatesDocumentos.Add(template);
                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Template de documento criado: {Template}", definition.Nome);
            }

            var precoExiste = await _dbContext.PrecosDocumentos
                .AnyAsync(item => item.TemplateId == template.Id, cancellationToken);
            if (!precoExiste)
            {
                _dbContext.PrecosDocumentos.Add(new PrecosDocumento(template.Id, definition.Preco));
                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Preço inicial configurado para o template: {Template}", definition.Nome);
            }
        }
    }

    private sealed record DocumentoTemplateSeed(
        string Nome,
        string Cabecalho,
        string Garantia,
        string Encerramento,
        decimal Preco);
}
