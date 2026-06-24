using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IREUA.Infrastructure.Migrations;

public partial class CriarTabelasFormacaoPessoa : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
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
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Pessoas_FormacaoReligiosa')
                ALTER TABLE dbo.Pessoas DROP CONSTRAINT FK_Pessoas_FormacaoReligiosa;

            IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Pessoas_FormacaoAcademica')
                ALTER TABLE dbo.Pessoas DROP CONSTRAINT FK_Pessoas_FormacaoAcademica;

            IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Pessoas_FormacaoReligiosaId' AND object_id = OBJECT_ID('dbo.Pessoas'))
                DROP INDEX IX_Pessoas_FormacaoReligiosaId ON dbo.Pessoas;

            IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Pessoas_FormacaoAcademicaId' AND object_id = OBJECT_ID('dbo.Pessoas'))
                DROP INDEX IX_Pessoas_FormacaoAcademicaId ON dbo.Pessoas;

            IF COL_LENGTH('dbo.Pessoas', 'FormacaoReligiosaId') IS NOT NULL
                ALTER TABLE dbo.Pessoas DROP COLUMN FormacaoReligiosaId;

            IF COL_LENGTH('dbo.Pessoas', 'FormacaoAcademicaId') IS NOT NULL
                ALTER TABLE dbo.Pessoas DROP COLUMN FormacaoAcademicaId;

            IF OBJECT_ID('dbo.FormacaoReligiosa', 'U') IS NOT NULL
                DROP TABLE dbo.FormacaoReligiosa;

            IF OBJECT_ID('dbo.FormacaoAcademica', 'U') IS NOT NULL
                DROP TABLE dbo.FormacaoAcademica;
            """);
    }
}
