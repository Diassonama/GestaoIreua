using System;
using System.Collections.Generic;
using IREUA.Domain.Entities.Scaffolded;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Persistence.Legacy;

public partial class IREUADbContext : DbContext
{
    public IREUADbContext(DbContextOptions<IREUADbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AgendaEvento> AgendaEventos { get; set; }

    public virtual DbSet<AnexosMinistro> AnexosMinistros { get; set; }

    public virtual DbSet<AssinantesDocumento> AssinantesDocumentos { get; set; }

    public virtual DbSet<CategoriasPatrimonio> CategoriasPatrimonios { get; set; }

    public virtual DbSet<Comunidade> Comunidades { get; set; }

    public virtual DbSet<ConfiguracaoSistema> ConfiguracaoSistemas { get; set; }

    public virtual DbSet<Contacto> Contactos { get; set; }

    public virtual DbSet<ControloSequencialGlobal> ControloSequencialGlobals { get; set; }

    public virtual DbSet<CotasMensaisComunidade> CotasMensaisComunidades { get; set; }

    public virtual DbSet<DocumentosEmitido> DocumentosEmitidos { get; set; }

    public virtual DbSet<Endereco> Enderecos { get; set; }

    public virtual DbSet<EstadosCivi> EstadosCivis { get; set; }

    public virtual DbSet<EstruturasIgreja> EstruturasIgrejas { get; set; }

    public virtual DbSet<FormasPagamento> FormasPagamentos { get; set; }

    public virtual DbSet<FormacaoAcademica> FormacoesAcademicas { get; set; }

    public virtual DbSet<FormacaoReligiosa> FormacoesReligiosas { get; set; }

    public virtual DbSet<Funco> Funcoes { get; set; }

    public virtual DbSet<Genero> Generos { get; set; }

    public virtual DbSet<HistoricoFuncoesEclesiastica> HistoricoFuncoesEclesiasticas { get; set; }

    public virtual DbSet<HistoricoLideresComunidade> HistoricoLideresComunidades { get; set; }

    public virtual DbSet<HistoricoNotificaco> HistoricoNotificacoes { get; set; }

    public virtual DbSet<LogsAuditorium> LogsAuditoria { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<ModelosEquipamento> ModelosEquipamentos { get; set; }

    public virtual DbSet<Municipio> Municipios { get; set; }

    public virtual DbSet<Patrimonio> Patrimonios { get; set; }

    public virtual DbSet<Pais> Paises { get; set; }

    public virtual DbSet<Pessoa> Pessoas { get; set; }

    public virtual DbSet<PrecosDocumento> PrecosDocumentos { get; set; }

    public virtual DbSet<Profile> Profiles { get; set; }

    public virtual DbSet<Provincia> Provincias { get; set; }

    public virtual DbSet<Regiao> Regiaos { get; set; }

    public virtual DbSet<SeriesDocumento> SeriesDocumentos { get; set; }

    public virtual DbSet<SeriesFinanceira> SeriesFinanceiras { get; set; }

    public virtual DbSet<StatusPagamento> StatusPagamentos { get; set; }

    public virtual DbSet<TemplatesDocumento> TemplatesDocumentos { get; set; }

    public virtual DbSet<TipoPessoa> TipoPessoas { get; set; }

    public virtual DbSet<TiposContacto> TiposContactos { get; set; }

    public virtual DbSet<TiposDocumentosAnexo> TiposDocumentosAnexos { get; set; }

    public virtual DbSet<TiposEstrutura> TiposEstruturas { get; set; }

    public virtual DbSet<TiposTransacao> TiposTransacaos { get; set; }

    public virtual DbSet<TransacoesFinanceira> TransacoesFinanceiras { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Visitante> Visitantes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AgendaEvento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AgendaEv__3214EC07ADD915E6");

            entity.HasIndex(e => e.DataInicio, "IX_Agenda_DataInicio");

            entity.Property(e => e.DataInicio).HasColumnType("datetime");
            entity.Property(e => e.DataRegisto)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DataTermino).HasColumnType("datetime");
            entity.Property(e => e.Localizacao)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.TipoEvento)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("CULTO");
            entity.Property(e => e.Titulo)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Comunidade).WithMany(p => p.AgendaEventos)
                .HasForeignKey(d => d.ComunidadeId)
                .HasConstraintName("FK__AgendaEve__Comun__078C1F06");
        });

        modelBuilder.Entity<AnexosMinistro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AnexosMi__3214EC0767FE859A");

            entity.ToTable("AnexosMinistro");

            entity.Property(e => e.ArquivoUrl)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataUpload)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Instituicao)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.NumeroDocumento)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Pessoa).WithMany(p => p.AnexosMinistros)
                .HasForeignKey(d => d.PessoaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AnexosMin__Pesso__6EC0713C");

            entity.HasOne(d => d.TipoDocumento).WithMany(p => p.AnexosMinistros)
                .HasForeignKey(d => d.TipoDocumentoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AnexosMin__TipoD__6FB49575");
        });

        modelBuilder.Entity<AssinantesDocumento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Assinant__3214EC07DA9485EF");

            entity.ToTable("AssinantesDocumento");

            entity.Property(e => e.Cargo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.TituloEclesiastico)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CategoriasPatrimonio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC07A5DA6E07");

            entity.ToTable("CategoriasPatrimonio");

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Comunidade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Comunida__3214EC071EFB571E");

            entity.Property(e => e.Bairro)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CodigoComunidade)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasComputedColumnSql("('COM-'+right('00'+CONVERT([varchar](5),[Id]),(2)))", true);
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActivo).HasDefaultValue(true);
            entity.Property(e => e.NomeLider)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.NumeroHomens);
            entity.Property(e => e.NumeroMulheres);
            entity.Property(e => e.NumeroJovens);
            entity.Property(e => e.NumeroCriancas);
            entity.Property(e => e.ResponsavelLocal)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ResponsavelMunicipal)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ResponsavelProvincial)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Rua)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Municipio).WithMany(p => p.Comunidades)
                .HasForeignKey(d => d.MunicipioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Comunidades_Municipios");
        });

        modelBuilder.Entity<ConfiguracaoSistema>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Configur__3214EC0726676CA2");

            entity.ToTable("ConfiguracaoSistema");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DataUltimaModificacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DiaVencimentoCota).HasDefaultValue(10);
            entity.Property(e => e.RegistosPorPagina).HasDefaultValue(10);
            entity.Property(e => e.TipoReciboPadrao)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("AG0");
            entity.Property(e => e.ValorCotaMensalPadrao).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Contacto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Contacto__3214EC07A80F3147");

            entity.Property(e => e.ResponsavelLider)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Valor)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.Comunidade).WithMany(p => p.Contactos)
                .HasForeignKey(d => d.ComunidadeId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Contactos__Comun__17F790F9");

            entity.HasOne(d => d.EstruturaIgreja).WithMany(p => p.Contactos)
                .HasForeignKey(d => d.EstruturaIgrejaId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Contactos__Estru__18EBB532");

            entity.HasOne(d => d.TipoContacto).WithMany(p => p.Contactos)
                .HasForeignKey(d => d.TipoContactoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Contactos__TipoC__17036CC0");
        });

        modelBuilder.Entity<ControloSequencialGlobal>(entity =>
        {
            entity.HasKey(e => e.Chave).HasName("PK__Controlo__97A44D76904A3963");

            entity.ToTable("ControloSequencialGlobal");

            entity.Property(e => e.Chave)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CotasMensaisComunidade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CotasMen__3214EC079853F0DF");

            entity.ToTable("CotasMensaisComunidade");

            entity.HasIndex(e => new { e.ComunidadeId, e.Mes, e.Ano }, "UK_Cota_Mes_Ano").IsUnique();

            entity.Property(e => e.DataPagamento).HasColumnType("datetime");
            entity.Property(e => e.NumeroFatura)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NumeroRecibo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StatusPagamento)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("PENDENTE");
            entity.Property(e => e.ValorObrigatorio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ValorPago).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Comunidade).WithMany(p => p.CotasMensaisComunidades)
                .HasForeignKey(d => d.ComunidadeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CotasMens__Comun__498EEC8D");
        });

        modelBuilder.Entity<DocumentosEmitido>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Document__3214EC07BBDAAAF9");

            entity.HasIndex(e => e.CodigoValidacao, "IX_DocumentosEmitidos_CodigoValidacao").IsUnique();

            entity.Property(e => e.Bairro)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CodigoValidacao).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DataEmissao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DataFim).HasColumnType("datetime");
            entity.Property(e => e.DataInicio)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NumeroDocumento)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rua)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ValidadeMeses).HasDefaultValue(12);

            entity.HasOne(d => d.AssinanteAuxiliar).WithMany(p => p.DocumentosEmitidoAssinanteAuxiliars)
                .HasForeignKey(d => d.AssinanteAuxiliarId)
                .HasConstraintName("FK__Documento__Assin__339FAB6E");

            entity.HasOne(d => d.AssinantePrincipal).WithMany(p => p.DocumentosEmitidoAssinantePrincipals)
                .HasForeignKey(d => d.AssinantePrincipalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Documento__Assin__32AB8735");

            entity.HasOne(d => d.Comunidade).WithMany(p => p.DocumentosEmitidos)
                .HasForeignKey(d => d.ComunidadeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Documento__Comun__2EDAF651");

            entity.HasOne(d => d.EstruturaIgreja).WithMany(p => p.DocumentosEmitidos)
                .HasForeignKey(d => d.EstruturaIgrejaId)
                .HasConstraintName("FK__Documento__Estru__2FCF1A8A");

            entity.HasOne(d => d.Pessoa).WithMany(p => p.DocumentosEmitidos)
                .HasForeignKey(d => d.PessoaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Documento__Pesso__2DE6D218");

            entity.HasOne(d => d.Serie).WithMany(p => p.DocumentosEmitidos)
                .HasForeignKey(d => d.SerieId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Documento__Serie__2CF2ADDF");
        });

        modelBuilder.Entity<Endereco>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Endereco__3214EC078CCA37B3");

            entity.Property(e => e.Bairro)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Rua)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Municipio).WithMany(p => p.Enderecos)
                .HasForeignKey(d => d.MunicipioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Enderecos__Munic__619B8048");
        });

        modelBuilder.Entity<EstadosCivi>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EstadosC__3214EC07BF8F5C77");

            entity.HasIndex(e => e.Nome, "UQ__EstadosC__7D8FE3B2DF6268FE").IsUnique();

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActivo).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EstruturasIgreja>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Estrutur__3214EC078C8FBB55");

            entity.ToTable("EstruturasIgreja", tb => tb.HasTrigger("TR_GerarCredencialEstrutura"));

            entity.Property(e => e.Bairro)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Credencial)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.NomeLider)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.NumeroHomens);
            entity.Property(e => e.NumeroMulheres);
            entity.Property(e => e.NumeroJovens);
            entity.Property(e => e.NumeroCriancas);
            entity.Property(e => e.ResponsavelLocal)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ResponsavelMunicipal)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ResponsavelProvincial)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Rua)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Comunidade).WithMany(p => p.EstruturasIgrejas)
                .HasForeignKey(d => d.ComunidadeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Estrutura__Comun__0F624AF8");

            entity.HasOne(d => d.Municipio).WithMany(p => p.EstruturasIgrejas)
                .HasForeignKey(d => d.MunicipioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EstruturasIgreja_Municipios");

            entity.HasOne(d => d.TipoEstrutura).WithMany(p => p.EstruturasIgrejas)
                .HasForeignKey(d => d.TipoEstruturaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Estrutura__TipoE__10566F31");
        });

        modelBuilder.Entity<FormasPagamento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FormasPa__3214EC07A6A612F3");

            entity.ToTable("FormasPagamento");

            entity.HasIndex(e => e.Codigo, "UQ__FormasPa__06370DAC63D0AEE9").IsUnique();

            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Funco>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Funcoes__3214EC072B802B5C");

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Generos__3214EC07928B5A6C");

            entity.HasIndex(e => e.Sigla, "UQ__Generos__3199C5EDFAEB6CBB").IsUnique();

            entity.HasIndex(e => e.Nome, "UQ__Generos__7D8FE3B2F74AF1C3").IsUnique();

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActivo).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Sigla)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<HistoricoFuncoesEclesiastica>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Historic__3214EC07F8F76223");

            entity.Property(e => e.DataRegisto)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LocalNomeacao)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Observacoes).HasMaxLength(250);
            entity.Property(e => e.Oficiante)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Funcao).WithMany(p => p.HistoricoFuncoesEclesiasticas)
                .HasForeignKey(d => d.FuncaoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Historico__Funca__74794A92");

            entity.HasOne(d => d.Pessoa).WithMany(p => p.HistoricoFuncoesEclesiasticas)
                .HasForeignKey(d => d.PessoaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Historico__Pesso__73852659");
        });

        modelBuilder.Entity<HistoricoLideresComunidade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Historic__3214EC07CECE997E");

            entity.ToTable("HistoricoLideresComunidade");

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MotivoAlteracao)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Observacoes)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.Comunidade).WithMany(p => p.HistoricoLideresComunidades)
                .HasForeignKey(d => d.ComunidadeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Historico__Comun__01142BA1");

            entity.HasOne(d => d.Pessoa).WithMany(p => p.HistoricoLideresComunidades)
                .HasForeignKey(d => d.PessoaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Historico__Pesso__02084FDA");
        });

        modelBuilder.Entity<HistoricoNotificaco>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Historic__3214EC07444F09D7");

            entity.HasIndex(e => e.ComunidadeId, "IX_Notificacoes_ComunidadeId");

            entity.Property(e => e.Assunto)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.DataEnvio)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Destinatario)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Meio)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.StatusEnvio)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("SUCESSO");

            entity.HasOne(d => d.Comunidade).WithMany(p => p.HistoricoNotificacos)
                .HasForeignKey(d => d.ComunidadeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Historico__Comun__6442E2C9");
        });

        modelBuilder.Entity<LogsAuditorium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LogsAudi__3214EC07D2BE7D9C");

            entity.HasIndex(e => e.Acao, "IX_Logs_Acao");

            entity.HasIndex(e => e.UtilizadorId, "IX_Logs_UtilizadorId");

            entity.Property(e => e.Acao)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DataRegisto)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RegistroId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TabelaAfetada)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Utilizador).WithMany(p => p.LogsAuditoria)
                .HasForeignKey(d => d.UtilizadorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LogsAudit__Utili__5F7E2DAC");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.Property(e => e.Icon)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Route)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_Menus_Menus_Parent");
        });

        modelBuilder.Entity<ModelosEquipamento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ModelosE__3214EC07ACC9124D");

            entity.ToTable("ModelosEquipamento");

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Marca)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.NomeModelo)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Categoria).WithMany(p => p.ModelosEquipamentos)
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ModelosEq__Categ__7C1A6C5A");
        });

        modelBuilder.Entity<Municipio>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DataRegisto).HasColumnName("Data_Registo");
            entity.Property(e => e.IdUsuario).HasColumnName("Id_Usuario");
            entity.Property(e => e.Municipio1)
                .HasMaxLength(40)
                .HasColumnName("Municipio");

            entity.HasOne(d => d.Provincia).WithMany(p => p.Municipios)
                .HasForeignKey(d => d.ProvinciaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Municipios_Provincias");
        });

        modelBuilder.Entity<Patrimonio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Patrimon__3214EC0738026DDA");

            entity.HasIndex(e => e.ComunidadeId, "IX_Patrimonios_ComunidadeId");

            entity.HasIndex(e => e.NumeroEtiqueta, "IX_Patrimonios_Etiqueta");

            entity.HasIndex(e => e.NumeroEtiqueta, "UQ__Patrimon__46A9663556D2572A").IsUnique();

            entity.Property(e => e.DataRegisto)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EstadoConservacao)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("BOM");
            entity.Property(e => e.FotoUrl)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NumeroEtiqueta)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NumeroSerie)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Observacoes).HasMaxLength(500);
            entity.Property(e => e.ValorAquisicao).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Comunidade).WithMany(p => p.Patrimonios)
                .HasForeignKey(d => d.ComunidadeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Patrimoni__Comun__00DF2177");

            entity.HasOne(d => d.Modelo).WithMany(p => p.Patrimonios)
                .HasForeignKey(d => d.ModeloId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Patrimoni__Model__01D345B0");
        });

        modelBuilder.Entity<Pais>(entity =>
        {
            entity.HasKey(e => e.IdPais);

            entity.ToTable("Pais");

            entity.Property(e => e.IdPais).HasColumnName("IdPais");
            entity.Property(e => e.PaisNome)
                .HasMaxLength(100)
                .HasColumnName("Pais");
            entity.Property(e => e.Nacionalidade)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sigla)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Pessoa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pessoas__3214EC078346369E");

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FotoUrl)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.FormacaoAcademica)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.FormacaoReligiosa)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.NumeroDocumento)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nacionalidade)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.AnoInicioMinisterio);
            entity.Property(e => e.PaisId);
            entity.Property(e => e.Bairro)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Rua)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EstadoCivilId)
                .IsRequired();
            entity.Property(e => e.GeneroId)
                .IsRequired();
            entity.Property(e => e.Telefone)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.FormacaoAcademicaCadastro).WithMany(p => p.Pessoas)
                .HasForeignKey(d => d.FormacaoAcademicaId)
                .HasConstraintName("FK_Pessoas_FormacaoAcademica");

            entity.HasOne(d => d.FormacaoReligiosaCadastro).WithMany(p => p.Pessoas)
                .HasForeignKey(d => d.FormacaoReligiosaId)
                .HasConstraintName("FK_Pessoas_FormacaoReligiosa");

            entity.HasOne(d => d.Comunidade).WithMany(p => p.Pessoas)
                .HasForeignKey(d => d.ComunidadeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pessoas__Comunid__7B5B524B");

            entity.HasOne(d => d.EstadoCivil).WithMany(p => p.Pessoas)
                .HasForeignKey(d => d.EstadoCivilId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pessoas__EstadoC__7D439ABD");

            entity.HasOne(d => d.EstruturaIgreja).WithMany()
                .HasForeignKey(d => d.EstruturaIgrejaId)
                .HasConstraintName("FK__Pessoas__Estrutu__7E37BEF6");

            entity.HasOne(d => d.Municipio).WithMany()
                .HasForeignKey(d => d.MunicipioId)
                .HasConstraintName("FK_Pessoas_Municipio");

            entity.HasOne(d => d.Pais).WithMany(p => p.Pessoas)
                .HasForeignKey(d => d.PaisId)
                .HasPrincipalKey(p => p.IdPais)
                .HasConstraintName("FK_Pessoas_Pais");

            entity.HasOne(d => d.Funcao).WithMany(p => p.Pessoas)
                .HasForeignKey(d => d.FuncaoId)
                .HasConstraintName("FK__Pessoas__FuncaoI__7A672E12");

            entity.HasOne(d => d.Genero).WithMany(p => p.Pessoas)
                .HasForeignKey(d => d.GeneroId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pessoas__GeneroI__7C4F7684");

            entity.HasOne(d => d.TipoPessoa).WithMany(p => p.Pessoas)
                .HasForeignKey(d => d.TipoPessoaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pessoas__TipoPes__797309D9");
        });

        modelBuilder.Entity<PrecosDocumento>(entity =>
        {
            entity.HasKey(e => e.TemplateId).HasName("PK__PrecosDo__F87ADD27F95BC2A1");

            entity.Property(e => e.TemplateId).ValueGeneratedNever();
            entity.Property(e => e.DataAtualizacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ValorEmissao).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Template).WithOne(p => p.PrecosDocumento)
                .HasForeignKey<PrecosDocumento>(d => d.TemplateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PrecosDoc__Templ__43D61337");
        });

        modelBuilder.Entity<Profile>(entity =>
        {
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasMany(d => d.Menus).WithMany(p => p.Profiles)
                .UsingEntity<Dictionary<string, object>>(
                    "ProfileMenu",
                    r => r.HasOne<Menu>().WithMany()
                        .HasForeignKey("MenuId")
                        .HasConstraintName("FK_ProfileMenus_Menus"),
                    l => l.HasOne<Profile>().WithMany()
                        .HasForeignKey("ProfileId")
                        .HasConstraintName("FK_ProfileMenus_Profiles"),
                    j =>
                    {
                        j.HasKey("ProfileId", "MenuId");
                        j.ToTable("ProfileMenus");
                    });
        });

        modelBuilder.Entity<Provincia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tb_Provincias");

            entity.Property(e => e.DataRegisto).HasColumnName("Data_Registo");
            entity.Property(e => e.IdUsuario).HasColumnName("Id_Usuario");
            entity.Property(e => e.Provincia1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Provincia");
        });

        modelBuilder.Entity<Regiao>(entity =>
        {
            entity.ToTable("Regiao");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Regiao1)
                .HasMaxLength(40)
                .HasColumnName("Regiao");
        });

        modelBuilder.Entity<SeriesDocumento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SeriesDo__3214EC07C10899C6");

            entity.ToTable("SeriesDocumento");

            entity.HasIndex(e => new { e.TemplateId, e.Ano }, "UK_Serie_Ano_Template").IsUnique();

            entity.Property(e => e.Ativa).HasDefaultValue(true);
            entity.Property(e => e.DataUltimoDoc).HasColumnType("datetime");
            entity.Property(e => e.Serie)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.SiglaDoc)
                .HasMaxLength(5)
                .IsUnicode(false);

            entity.HasOne(d => d.Template).WithMany(p => p.SeriesDocumentos)
                .HasForeignKey(d => d.TemplateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SeriesDoc__Templ__245D67DE");
        });

        modelBuilder.Entity<SeriesFinanceira>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SeriesFi__3214EC079735F9C7");

            entity.HasIndex(e => new { e.TipoDocumento, e.Ano }, "UK_SeriesFinanceiras_Tipo_Ano").IsUnique();

            entity.Property(e => e.TipoDocumento)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StatusPagamento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StatusPa__3214EC07D011FDBD");

            entity.HasIndex(e => e.Codigo, "UQ__StatusPa__06370DACB374A66A").IsUnique();

            entity.Property(e => e.Codigo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CorHexadecimal)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasDefaultValue("#CCCCCC");
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TemplatesDocumento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Template__3214EC0787EF2F56");

            entity.ToTable("TemplatesDocumento");

            entity.HasIndex(e => e.Nome, "UQ__Template__7D8FE3B2B0941AF8").IsUnique();

            entity.Property(e => e.DataAtualizacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TipoPessoa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TipoPess__3214EC07AED0FE1C");

            entity.ToTable("TipoPessoa");

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FormacaoAcademica>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_FormacaoAcademica");

            entity.ToTable("FormacaoAcademica");

            entity.HasIndex(e => e.Nome, "UQ_FormacaoAcademica_Nome").IsUnique();

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FormacaoReligiosa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_FormacaoReligiosa");

            entity.ToTable("FormacaoReligiosa");

            entity.HasIndex(e => e.Nome, "UQ_FormacaoReligiosa_Nome").IsUnique();

            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TiposContacto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TipoContactos");

            entity.ToTable("TiposContacto");

            entity.HasIndex(e => e.Nome, "UQ_TipoContactos_Designacao").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TiposDocumentosAnexo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TiposDoc__3214EC077C2AA8F9");

            entity.HasIndex(e => e.Codigo, "UQ__TiposDoc__06370DACC494A1EC").IsUnique();

            entity.Property(e => e.Codigo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TiposEstrutura>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TiposEst__3214EC07461E5BB3");

            entity.ToTable("TiposEstrutura");

            entity.HasIndex(e => e.Nome, "UQ__TiposEst__7D8FE3B23445D1C8").IsUnique();

            entity.HasIndex(e => e.Prefixo, "UQ__TiposEst__BDFD43EBA32446C2").IsUnique();

            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Prefixo)
                .HasMaxLength(3)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TiposTransacao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TiposTra__3214EC07CB779DB4");

            entity.ToTable("TiposTransacao");

            entity.HasIndex(e => e.Codigo, "UQ__TiposTra__06370DACE5935744").IsUnique();

            entity.Property(e => e.Categoria)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Codigo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TransacoesFinanceira>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Transaco__3214EC0709806349");

            entity.Property(e => e.DataRegisto)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Descricao).HasMaxLength(255);
            entity.Property(e => e.Valor).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Comunidade).WithMany(p => p.TransacoesFinanceiras)
                .HasForeignKey(d => d.ComunidadeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Transacoe__Comun__4E53A1AA");

            entity.HasOne(d => d.CotaMensal).WithMany(p => p.TransacoesFinanceiras)
                .HasForeignKey(d => d.CotaMensalId)
                .HasConstraintName("FK__Transacoe__CotaM__51300E55");

            entity.HasOne(d => d.DocumentoEmitido).WithMany(p => p.TransacoesFinanceiras)
                .HasForeignKey(d => d.DocumentoEmitidoId)
                .HasConstraintName("FK__Transacoe__Docum__503BEA1C");

            entity.HasOne(d => d.FormaPagamento).WithMany(p => p.TransacoesFinanceiras)
                .HasForeignKey(d => d.FormaPagamentoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transacoes_FormasPagamento");

            entity.HasOne(d => d.Utilizador).WithMany(p => p.TransacoesFinanceiras)
                .HasForeignKey(d => d.UtilizadorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Transacoe__Utili__5224328E");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.ComunidadeId, "IX_Users_ComunidadeId");

            entity.HasIndex(e => e.EstruturaIgrejaId, "IX_Users_EstruturaIgrejaId");

            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Comunidade).WithMany(p => p.Users)
                .HasForeignKey(d => d.ComunidadeId)
                .HasConstraintName("FK_Users_Comunidades");

            entity.HasOne(d => d.EstruturaIgreja).WithMany(p => p.Users)
                .HasForeignKey(d => d.EstruturaIgrejaId)
                .HasConstraintName("FK_Users_EstruturasIgreja");

            entity.HasOne(d => d.Profile).WithMany(p => p.Users)
                .HasForeignKey(d => d.ProfileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Profiles");
        });

        modelBuilder.Entity<Visitante>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Visitant__3214EC0735907D79");

            entity.HasIndex(e => e.ComunidadeId, "IX_Visitantes_ComunidadeId");

            entity.HasIndex(e => e.EstruturaIgrejaId, "IX_Visitantes_EstruturaIgrejaId");

            entity.Property(e => e.ConvidadoPor)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.DataRegisto)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DataVisita).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Endereco).HasMaxLength(200);
            entity.Property(e => e.EstadoIntegracao)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("NOVO");
            entity.Property(e => e.NomeCompleto)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Telefone)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.Comunidade).WithMany(p => p.Visitantes)
                .HasForeignKey(d => d.ComunidadeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Visitante__Comun__0D44F85C");

            entity.HasOne(d => d.EstruturaIgreja).WithMany()
                .HasForeignKey(d => d.EstruturaIgrejaId)
                .HasConstraintName("FK_Visitantes_EstruturasIgreja");
        });
        modelBuilder.HasSequence("SeqCredencialFilhos");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
