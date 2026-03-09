using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RolezinWebMvc.Models.Entities;

public partial class RolezinDbContext : DbContext
{
    public RolezinDbContext()
    {
    }

    public RolezinDbContext(DbContextOptions<RolezinDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Assinante> Assinantes { get; set; }

    public virtual DbSet<Bloqueio> Bloqueios { get; set; }

    public virtual DbSet<Categorium> Categoria { get; set; }

    public virtual DbSet<Cidade> Cidades { get; set; }

    public virtual DbSet<Colecao> Colecaos { get; set; }

    public virtual DbSet<ColecaoItem> ColecaoItems { get; set; }

    public virtual DbSet<Comentario> Comentarios { get; set; }

    public virtual DbSet<ConquistaProgresso> ConquistaProgressos { get; set; }

    public virtual DbSet<Conquistum> Conquista { get; set; }

    public virtual DbSet<CurtidaComentario> CurtidaComentarios { get; set; }

    public virtual DbSet<CurtidaPublicacao> CurtidaPublicacaos { get; set; }

    public virtual DbSet<Denuncium> Denuncia { get; set; }

    public virtual DbSet<Documento> Documentos { get; set; }

    public virtual DbSet<Estabelecimento> Estabelecimentos { get; set; }

    public virtual DbSet<EstabelecimentoDono> EstabelecimentoDonos { get; set; }

    public virtual DbSet<Evento> Eventos { get; set; }

    public virtual DbSet<Hashtag> Hashtags { get; set; }

    public virtual DbSet<HistoricoXp> HistoricoXps { get; set; }

    public virtual DbSet<HorarioFuncionamento> HorarioFuncionamentos { get; set; }

    public virtual DbSet<InteressePerfil> InteressePerfils { get; set; }

    public virtual DbSet<LinkExterno> LinkExternos { get; set; }

    public virtual DbSet<LoginUsuario> LoginUsuarios { get; set; }

    public virtual DbSet<Midium> Midia { get; set; }

    public virtual DbSet<ModeracaoFila> ModeracaoFilas { get; set; }

    public virtual DbSet<Notificacao> Notificacaos { get; set; }

    public virtual DbSet<Papel> Papels { get; set; }

    public virtual DbSet<PapelPermissao> PapelPermissaos { get; set; }

    public virtual DbSet<Perfil> Perfils { get; set; }

    public virtual DbSet<PerfilConquistum> PerfilConquista { get; set; }

    public virtual DbSet<PerfilProgresso> PerfilProgressos { get; set; }

    public virtual DbSet<Permissao> Permissaos { get; set; }

    public virtual DbSet<Plano> Planos { get; set; }

    public virtual DbSet<Publicacao> Publicacaos { get; set; }

    public virtual DbSet<PublicacaoEstatistica> PublicacaoEstatisticas { get; set; }

    public virtual DbSet<PublicacaoHashtag> PublicacaoHashtags { get; set; }

    public virtual DbSet<Relacionamento> Relacionamentos { get; set; }

    public virtual DbSet<RoleItem> RoleItems { get; set; }

    public virtual DbSet<RoleItemDetalhe> RoleItemDetalhes { get; set; }

    public virtual DbSet<RolePublicacao> RolePublicacaos { get; set; }

    public virtual DbSet<Silenciamento> Silenciamentos { get; set; }

    public virtual DbSet<Telefone> Telefones { get; set; }

    public virtual DbSet<TermoAceiteUsuario> TermoAceiteUsuarios { get; set; }

    public virtual DbSet<TermoUso> TermoUsos { get; set; }

    public virtual DbSet<TipoLink> TipoLinks { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<UsuarioPapel> UsuarioPapels { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=rolezinScript;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Assinante>(entity =>
        {
            entity.HasKey(e => e.IdAssinante);

            entity.ToTable("Assinante", "commerce");

            entity.HasIndex(e => new { e.IdEstabelecimento, e.IdPlano }, "UQ_Assinante_Estab_Ativo")
                .IsUnique()
                .HasFilter("([idEstabelecimento] IS NOT NULL AND [statusAssinatura]=(1))");

            entity.HasIndex(e => new { e.IdPerfil, e.IdPlano }, "UQ_Assinante_Perfil_Ativo")
                .IsUnique()
                .HasFilter("([idPerfil] IS NOT NULL AND [statusAssinatura]=(1))");

            entity.Property(e => e.IdAssinante)
                .ValueGeneratedNever()
                .HasColumnName("idAssinante");
            entity.Property(e => e.DataExpiracao).HasColumnName("dataExpiracao");
            entity.Property(e => e.DataInicio)
                .HasDefaultValueSql("(getdate())", "DF_Assinante_dataInicio")
                .HasColumnName("dataInicio");
            entity.Property(e => e.IdEstabelecimento).HasColumnName("idEstabelecimento");
            entity.Property(e => e.IdPerfil).HasColumnName("idPerfil");
            entity.Property(e => e.IdPlano).HasColumnName("idPlano");
            entity.Property(e => e.StatusAssinatura)
                .HasDefaultValue((byte)1, "DF_Assinante_statusAssinatura")
                .HasColumnName("statusAssinatura");

            entity.HasOne(d => d.IdEstabelecimentoNavigation).WithMany(p => p.Assinantes)
                .HasForeignKey(d => d.IdEstabelecimento)
                .HasConstraintName("FK_Assinante_Estabelecimento");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany(p => p.Assinantes)
                .HasForeignKey(d => d.IdPerfil)
                .HasConstraintName("FK_Assinante_Perfil");

            entity.HasOne(d => d.IdPlanoNavigation).WithMany(p => p.Assinantes)
                .HasForeignKey(d => d.IdPlano)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assinante_Plano");
        });

        modelBuilder.Entity<Bloqueio>(entity =>
        {
            entity.HasKey(e => new { e.IdBloqueador, e.IdBloqueado });

            entity.ToTable("Bloqueio", "account");

            entity.Property(e => e.IdBloqueador).HasColumnName("idBloqueador");
            entity.Property(e => e.IdBloqueado).HasColumnName("idBloqueado");
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())", "DF_Bloqueio_Data")
                .HasColumnName("dataCriacao");

            entity.HasOne(d => d.IdBloqueadoNavigation).WithMany(p => p.BloqueioIdBloqueadoNavigations)
                .HasForeignKey(d => d.IdBloqueado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bloqueio_Bloqueado");

            entity.HasOne(d => d.IdBloqueadorNavigation).WithMany(p => p.BloqueioIdBloqueadorNavigations)
                .HasForeignKey(d => d.IdBloqueador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bloqueio_Bloqueador");
        });

        modelBuilder.Entity<Categorium>(entity =>
        {
            entity.HasKey(e => e.IdCategoria);

            entity.ToTable("Categoria", "business");

            entity.HasIndex(e => e.NomeCategoria, "IX_Categoria_Nome");

            entity.HasIndex(e => e.NomeCategoria, "UQ_Categoria_Nome").IsUnique();

            entity.Property(e => e.IdCategoria)
                .ValueGeneratedNever()
                .HasColumnName("idCategoria");
            entity.Property(e => e.NomeCategoria)
                .HasMaxLength(100)
                .HasColumnName("nomeCategoria");
            entity.Property(e => e.StatusCategoria)
                .HasDefaultValue((byte)1, "DF_Categoria_statusCategoria")
                .HasColumnName("statusCategoria");
        });

        modelBuilder.Entity<Cidade>(entity =>
        {
            entity.HasKey(e => e.IdCidade);

            entity.ToTable("Cidade", "business");

            entity.HasIndex(e => new { e.Cidade1, e.Estado }, "IX_Cidade_Estado");

            entity.HasIndex(e => new { e.Cidade1, e.Estado }, "UQ_Cidade_Estado").IsUnique();

            entity.Property(e => e.IdCidade).HasColumnName("idCidade");
            entity.Property(e => e.Cidade1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("cidade");
            entity.Property(e => e.Estado)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("estado");
        });

        modelBuilder.Entity<Colecao>(entity =>
        {
            entity.HasKey(e => e.IdColecao);

            entity.ToTable("Colecao", "social");

            entity.HasIndex(e => e.IdPerfil, "IX_Colecao_Perfil");

            entity.HasIndex(e => new { e.IdPerfil, e.NomeColecao }, "UQ_Colecao_PerfilNome").IsUnique();

            entity.Property(e => e.IdColecao)
                .ValueGeneratedNever()
                .HasColumnName("idColecao");
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())", "DF_Colecao_Data")
                .HasColumnName("dataCriacao");
            entity.Property(e => e.DescricaoColecao)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("descricaoColecao");
            entity.Property(e => e.IdPerfil).HasColumnName("idPerfil");
            entity.Property(e => e.NomeColecao)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nomeColecao");
            entity.Property(e => e.StatusColecao)
                .HasDefaultValue((byte)1, "DF_Colecao_statusColecao")
                .HasColumnName("statusColecao");
            entity.Property(e => e.Visualizacao).HasColumnName("visualizacao");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany(p => p.Colecaos)
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Colecao_Perfil");
        });

        modelBuilder.Entity<ColecaoItem>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ColecaoItem", "social");

            entity.HasIndex(e => new { e.IdColecao, e.IdEstabelecimento }, "UQ_ColecaoItem_Estabelecimento")
                .IsUnique()
                .HasFilter("([idEstabelecimento] IS NOT NULL)");

            entity.HasIndex(e => new { e.IdColecao, e.IdEvento }, "UQ_ColecaoItem_Evento")
                .IsUnique()
                .HasFilter("([idEvento] IS NOT NULL)");

            entity.HasIndex(e => new { e.IdColecao, e.IdPublicacao }, "UQ_ColecaoItem_Publicacao")
                .IsUnique()
                .HasFilter("([idPublicacao] IS NOT NULL)");

            entity.Property(e => e.DataAdicao)
                .HasDefaultValueSql("(getdate())", "DF_ColecaoItem_Data")
                .HasColumnName("dataAdicao");
            entity.Property(e => e.IdColecao).HasColumnName("idColecao");
            entity.Property(e => e.IdEstabelecimento).HasColumnName("idEstabelecimento");
            entity.Property(e => e.IdEvento).HasColumnName("idEvento");
            entity.Property(e => e.IdPublicacao).HasColumnName("idPublicacao");

            entity.HasOne(d => d.IdColecaoNavigation).WithMany()
                .HasForeignKey(d => d.IdColecao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ColecaoItem_Colecao");

            entity.HasOne(d => d.IdEstabelecimentoNavigation).WithMany()
                .HasForeignKey(d => d.IdEstabelecimento)
                .HasConstraintName("FK_ColecaoItem_Estabelecimento");

            entity.HasOne(d => d.IdEventoNavigation).WithMany()
                .HasForeignKey(d => d.IdEvento)
                .HasConstraintName("FK_ColecaoItem_Evento");

            entity.HasOne(d => d.IdPublicacaoNavigation).WithMany()
                .HasForeignKey(d => d.IdPublicacao)
                .HasConstraintName("FK_ColecaoItem_Publicacao");
        });

        modelBuilder.Entity<Comentario>(entity =>
        {
            entity.HasKey(e => e.IdComentario);

            entity.ToTable("Comentario", "social");

            entity.HasIndex(e => e.IdPerfil, "IX_Comentario_Perfil");

            entity.HasIndex(e => e.IdPublicacao, "IX_Comentario_Publicacao");

            entity.Property(e => e.IdComentario)
                .ValueGeneratedNever()
                .HasColumnName("idComentario");
            entity.Property(e => e.Comentario1)
                .HasMaxLength(1000)
                .HasColumnName("comentario");
            entity.Property(e => e.DataComentario)
                .HasDefaultValueSql("(getdate())", "DF_Comentario_Data")
                .HasColumnName("dataComentario");
            entity.Property(e => e.IdComentarioPai).HasColumnName("idComentarioPai");
            entity.Property(e => e.IdPerfil).HasColumnName("idPerfil");
            entity.Property(e => e.IdPublicacao).HasColumnName("idPublicacao");
            entity.Property(e => e.StatusComentario)
                .HasDefaultValue((byte)1, "DF_Comentario_statusComentario")
                .HasColumnName("statusComentario");

            entity.HasOne(d => d.IdComentarioPaiNavigation).WithMany(p => p.InverseIdComentarioPaiNavigation)
                .HasForeignKey(d => d.IdComentarioPai)
                .HasConstraintName("FK_Comentario_Pai");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany(p => p.Comentarios)
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Comentario_Perfil");

            entity.HasOne(d => d.IdPublicacaoNavigation).WithMany(p => p.Comentarios)
                .HasForeignKey(d => d.IdPublicacao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Comentario_Publicacao");
        });

        modelBuilder.Entity<ConquistaProgresso>(entity =>
        {
            entity.HasKey(e => new { e.IdPerfil, e.IdConquista });

            entity.ToTable("ConquistaProgresso", "gamification");

            entity.HasIndex(e => e.Progresso, "IX_ConquistaProgresso_Progresso");

            entity.Property(e => e.IdPerfil).HasColumnName("idPerfil");
            entity.Property(e => e.IdConquista).HasColumnName("idConquista");
            entity.Property(e => e.DataAtualizacao)
                .HasDefaultValueSql("(getdate())", "DF_ConquistaProgresso_Data")
                .HasColumnName("dataAtualizacao");
            entity.Property(e => e.Progresso).HasColumnName("progresso");

            entity.HasOne(d => d.IdConquistaNavigation).WithMany(p => p.ConquistaProgressos)
                .HasForeignKey(d => d.IdConquista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConquistaProgresso_Conquista");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany(p => p.ConquistaProgressos)
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConquistaProgresso_Perfil");
        });

        modelBuilder.Entity<Conquistum>(entity =>
        {
            entity.HasKey(e => e.IdConquista);

            entity.ToTable("Conquista", "gamification");

            entity.HasIndex(e => e.NomeConquista, "UQ_Conquista_Nome").IsUnique();

            entity.Property(e => e.IdConquista).HasColumnName("idConquista");
            entity.Property(e => e.DescricaoConquista)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descricaoConquista");
            entity.Property(e => e.ImagemConquistaUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("imagemConquistaUrl");
            entity.Property(e => e.NomeConquista)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nomeConquista");
            entity.Property(e => e.StatusConquista)
                .HasDefaultValue((byte)1, "DF_Conquista_statusConquista")
                .HasColumnName("statusConquista");
            entity.Property(e => e.TipoConquista)
                .HasDefaultValue((byte)1, "DF_Conquista_Tipo")
                .HasColumnName("tipoConquista");
            entity.Property(e => e.ValorConquista).HasColumnName("valorConquista");
        });

        modelBuilder.Entity<CurtidaComentario>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CurtidaComentario", "social");

            entity.HasIndex(e => new { e.IdPerfil, e.IdComentario }, "UQ_CurtidaComentario_PerfilComentario").IsUnique();

            entity.Property(e => e.DataCurtida)
                .HasDefaultValueSql("(getdate())", "DF_CurtidaComentario_Data")
                .HasColumnName("dataCurtida");
            entity.Property(e => e.IdComentario).HasColumnName("idComentario");
            entity.Property(e => e.IdPerfil).HasColumnName("idPerfil");

            entity.HasOne(d => d.IdComentarioNavigation).WithMany()
                .HasForeignKey(d => d.IdComentario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CurtidaComentario_Comentario");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany()
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CurtidaComentario_Perfil");
        });

        modelBuilder.Entity<CurtidaPublicacao>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CurtidaPublicacao", "social");

            entity.HasIndex(e => new { e.IdPerfil, e.IdPublicacao }, "UQ_Curtida_PerfilPublicacao").IsUnique();

            entity.Property(e => e.DataCurtida)
                .HasDefaultValueSql("(getdate())", "DF_Curtida_Data")
                .HasColumnName("dataCurtida");
            entity.Property(e => e.IdPerfil).HasColumnName("idPerfil");
            entity.Property(e => e.IdPublicacao).HasColumnName("idPublicacao");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany()
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Curtida_Perfil");

            entity.HasOne(d => d.IdPublicacaoNavigation).WithMany()
                .HasForeignKey(d => d.IdPublicacao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Curtida_Publicacao");
        });

        modelBuilder.Entity<Denuncium>(entity =>
        {
            entity.HasKey(e => e.IdDenuncia);

            entity.ToTable("Denuncia", "operation");

            entity.HasIndex(e => e.IdDenunciado, "IX_Denuncia_Denunciado");

            entity.HasIndex(e => e.IdDenunciante, "IX_Denuncia_Denunciante");

            entity.Property(e => e.IdDenuncia)
                .ValueGeneratedNever()
                .HasColumnName("idDenuncia");
            entity.Property(e => e.DataDenuncia)
                .HasDefaultValueSql("(getdate())", "DF_Denuncia_Data")
                .HasColumnName("dataDenuncia");
            entity.Property(e => e.DescricaoDenuncia)
                .HasMaxLength(1000)
                .HasColumnName("descricaoDenuncia");
            entity.Property(e => e.IdComentario).HasColumnName("idComentario");
            entity.Property(e => e.IdDenunciado).HasColumnName("idDenunciado");
            entity.Property(e => e.IdDenunciante).HasColumnName("idDenunciante");
            entity.Property(e => e.IdEvento).HasColumnName("idEvento");
            entity.Property(e => e.IdPublicacao).HasColumnName("idPublicacao");
            entity.Property(e => e.Motivo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("motivo");
            entity.Property(e => e.StatusDenuncia)
                .HasDefaultValue((byte)1, "DF_Denuncia_statusDenuncia")
                .HasColumnName("statusDenuncia");

            entity.HasOne(d => d.IdComentarioNavigation).WithMany(p => p.Denuncia)
                .HasForeignKey(d => d.IdComentario)
                .HasConstraintName("FK_Denuncia_Comentario");

            entity.HasOne(d => d.IdDenunciadoNavigation).WithMany(p => p.DenunciumIdDenunciadoNavigations)
                .HasForeignKey(d => d.IdDenunciado)
                .HasConstraintName("FK_Denuncia_PerfilAlvo");

            entity.HasOne(d => d.IdDenuncianteNavigation).WithMany(p => p.DenunciumIdDenuncianteNavigations)
                .HasForeignKey(d => d.IdDenunciante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Denuncia_Denunciante");

            entity.HasOne(d => d.IdEventoNavigation).WithMany(p => p.Denuncia)
                .HasForeignKey(d => d.IdEvento)
                .HasConstraintName("FK_Denuncia_Evento");

            entity.HasOne(d => d.IdPublicacaoNavigation).WithMany(p => p.Denuncia)
                .HasForeignKey(d => d.IdPublicacao)
                .HasConstraintName("FK_Denuncia_Publicacao");
        });

        modelBuilder.Entity<Documento>(entity =>
        {
            entity.HasKey(e => e.IdDocumento);

            entity.ToTable("Documento", "account");

            entity.HasIndex(e => e.Cpf, "UQ_Documento_CPF").IsUnique();

            entity.HasIndex(e => e.IdUsuario, "UQ_Documento_Usuario").IsUnique();

            entity.Property(e => e.IdDocumento)
                .ValueGeneratedNever()
                .HasColumnName("idDocumento");
            entity.Property(e => e.Cpf)
                .HasMaxLength(11)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cpf");
            entity.Property(e => e.DataNascimento).HasColumnName("dataNascimento");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.NomeCompleto)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nomeCompleto");
            entity.Property(e => e.StatusDocumento)
                .HasDefaultValue((byte)1, "DF_Usuario_statusDocumento")
                .HasColumnName("statusDocumento");

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Documento)
                .HasForeignKey<Documento>(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Documento_Usuario");
        });

        modelBuilder.Entity<Estabelecimento>(entity =>
        {
            entity.HasKey(e => e.IdEstabelecimento);

            entity.ToTable("Estabelecimento", "business");

            entity.HasIndex(e => e.IdCategoria, "IX_Estabelecimento_Categoria");

            entity.HasIndex(e => e.NomeEstabelecimento, "IX_Estabelecimento_Nome");

            entity.HasIndex(e => e.OsmId, "UQ_Estabelecimento_OsmId").IsUnique();

            entity.Property(e => e.IdEstabelecimento)
                .ValueGeneratedNever()
                .HasColumnName("idEstabelecimento");
            entity.Property(e => e.FaixaPreco)
                .HasColumnType("decimal(3, 2)")
                .HasColumnName("faixaPreco");
            entity.Property(e => e.IdCategoria).HasColumnName("idCategoria");
            entity.Property(e => e.IdCidade).HasColumnName("idCidade");
            entity.Property(e => e.IdEstabelecimentoSucessor).HasColumnName("idEstabelecimentoSucessor");
            entity.Property(e => e.MediaAvaliacao)
                .HasColumnType("decimal(3, 2)")
                .HasColumnName("mediaAvaliacao");
            entity.Property(e => e.NomeEstabelecimento)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nomeEstabelecimento");
            entity.Property(e => e.OsmId).HasColumnName("osmId");
            entity.Property(e => e.StatusEstabelecimento)
                .HasDefaultValue((byte)1, "DF_Estabelecimento_statusEstabelecimento")
                .HasColumnName("statusEstabelecimento");
            entity.Property(e => e.TipoAssinatura).HasColumnName("tipoAssinatura");
            entity.Property(e => e.Verificacao).HasColumnName("verificacao");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Estabelecimentos)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Estabelecimento_Categoria");

            entity.HasOne(d => d.IdCidadeNavigation).WithMany(p => p.Estabelecimentos)
                .HasForeignKey(d => d.IdCidade)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Estabelecimento_Cidade");

            entity.HasOne(d => d.IdEstabelecimentoSucessorNavigation).WithMany(p => p.InverseIdEstabelecimentoSucessorNavigation)
                .HasForeignKey(d => d.IdEstabelecimentoSucessor)
                .HasConstraintName("FK_Estabelecimento_EstabelecimentoSucessor");
        });

        modelBuilder.Entity<EstabelecimentoDono>(entity =>
        {
            entity.HasKey(e => new { e.IdUsuario, e.IdEstabelecimento });

            entity.ToTable("EstabelecimentoDono", "business");

            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.IdEstabelecimento).HasColumnName("idEstabelecimento");
            entity.Property(e => e.DataVinculo)
                .HasDefaultValueSql("(getdate())", "DF_EstabelecimentoDono_dataVinculo")
                .HasColumnName("dataVinculo");
            entity.Property(e => e.DocumentoComprobatorioUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("documentoComprobatorioUrl");
            entity.Property(e => e.StatusVinculo)
                .HasDefaultValue((byte)1, "DF_EstabelecimentoDono_statusVinculo")
                .HasColumnName("statusVinculo");

            entity.HasOne(d => d.IdEstabelecimentoNavigation).WithMany(p => p.EstabelecimentoDonos)
                .HasForeignKey(d => d.IdEstabelecimento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EstabelecimentoDono_Estabelecimento");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.EstabelecimentoDonos)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EstabelecimentoDono_Usuario");
        });

        modelBuilder.Entity<Evento>(entity =>
        {
            entity.HasKey(e => e.IdEvento);

            entity.ToTable("Evento", "business");

            entity.Property(e => e.IdEvento)
                .ValueGeneratedNever()
                .HasColumnName("idEvento");
            entity.Property(e => e.DataFim).HasColumnName("dataFim");
            entity.Property(e => e.DataInicio).HasColumnName("dataInicio");
            entity.Property(e => e.Descricao)
                .HasMaxLength(1000)
                .HasColumnName("descricao");
            entity.Property(e => e.IdCategoria).HasColumnName("idCategoria");
            entity.Property(e => e.IdCidade).HasColumnName("idCidade");
            entity.Property(e => e.IdEstabelecimento).HasColumnName("idEstabelecimento");
            entity.Property(e => e.IdPerfilCriador).HasColumnName("idPerfilCriador");
            entity.Property(e => e.MediaAvaliacao)
                .HasDefaultValue(0.00m, "DF_Evento_mediaAvaliacao")
                .HasColumnType("decimal(3, 2)")
                .HasColumnName("mediaAvaliacao");
            entity.Property(e => e.Nome)
                .HasMaxLength(150)
                .HasColumnName("nome");
            entity.Property(e => e.QuantidadeAvaliacao).HasColumnName("quantidadeAvaliacao");
            entity.Property(e => e.Recorente).HasColumnName("recorente");
            entity.Property(e => e.StatusEvento)
                .HasDefaultValue((byte)1, "DF_Evento_statusEvento")
                .HasColumnName("statusEvento");
            entity.Property(e => e.Verificacao)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("Pendente", "DF_Evento_verificacao")
                .HasColumnName("verificacao");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Eventos)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Evento_Categoria");

            entity.HasOne(d => d.IdCidadeNavigation).WithMany(p => p.Eventos)
                .HasForeignKey(d => d.IdCidade)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Evento_Cidade");

            entity.HasOne(d => d.IdEstabelecimentoNavigation).WithMany(p => p.Eventos)
                .HasForeignKey(d => d.IdEstabelecimento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Evento_Estabelecimento");

            entity.HasOne(d => d.IdPerfilCriadorNavigation).WithMany(p => p.Eventos)
                .HasForeignKey(d => d.IdPerfilCriador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Evento_Perfil");
        });

        modelBuilder.Entity<Hashtag>(entity =>
        {
            entity.HasKey(e => e.IdHashtag);

            entity.ToTable("Hashtag", "social");

            entity.HasIndex(e => e.NomeHashtag, "IX_Hashtag_Nome");

            entity.HasIndex(e => e.NomeHashtag, "UQ_Hashtag_Nome").IsUnique();

            entity.Property(e => e.IdHashtag).HasColumnName("idHashtag");
            entity.Property(e => e.NomeHashtag)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nomeHashtag");
            entity.Property(e => e.StatusHashtag)
                .HasDefaultValue((byte)1, "DF_Hashtag_statusHashtag")
                .HasColumnName("statusHashtag");
        });

        modelBuilder.Entity<HistoricoXp>(entity =>
        {
            entity.HasKey(e => e.IdHistoricoXp).HasName("PK_HistoricoXP_HistoricoXP");

            entity.ToTable("HistoricoXP", "gamification");

            entity.Property(e => e.IdHistoricoXp)
                .ValueGeneratedNever()
                .HasColumnName("idHistoricoXP");
            entity.Property(e => e.DataGanho)
                .HasDefaultValueSql("(getdate())", "DF_HistoricoXP_dataGanho")
                .HasColumnName("dataGanho");
            entity.Property(e => e.IdComentario).HasColumnName("idComentario");
            entity.Property(e => e.IdEstabelecimento).HasColumnName("idEstabelecimento");
            entity.Property(e => e.IdPerfil).HasColumnName("idPerfil");
            entity.Property(e => e.IdPublicacao).HasColumnName("idPublicacao");
            entity.Property(e => e.Motivo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("motivo");
            entity.Property(e => e.QuantidadeXp).HasColumnName("quantidadeXP");

            entity.HasOne(d => d.IdComentarioNavigation).WithMany(p => p.HistoricoXps)
                .HasForeignKey(d => d.IdComentario)
                .HasConstraintName("FK_HistoricoXP_Comentario");

            entity.HasOne(d => d.IdEstabelecimentoNavigation).WithMany(p => p.HistoricoXps)
                .HasForeignKey(d => d.IdEstabelecimento)
                .HasConstraintName("FK_HistoricoXP_Estabeleciment");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany(p => p.HistoricoXps)
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistoricoXP_Perfil");

            entity.HasOne(d => d.IdPublicacaoNavigation).WithMany(p => p.HistoricoXps)
                .HasForeignKey(d => d.IdPublicacao)
                .HasConstraintName("FK_HistoricoXP_idPublicacao");
        });

        modelBuilder.Entity<HorarioFuncionamento>(entity =>
        {
            entity.HasKey(e => e.IdHorario);

            entity.ToTable("HorarioFuncionamento", "business");

            entity.HasIndex(e => e.IdEstabelecimento, "IX_HorarioFuncionamento_Estabelecimento");

            entity.Property(e => e.IdHorario)
                .ValueGeneratedNever()
                .HasColumnName("idHorario");
            entity.Property(e => e.DiaSemana).HasColumnName("diaSemana");
            entity.Property(e => e.HoraAbertura).HasColumnName("horaAbertura");
            entity.Property(e => e.HoraFechamento).HasColumnName("horaFechamento");
            entity.Property(e => e.IdEstabelecimento).HasColumnName("idEstabelecimento");

            entity.HasOne(d => d.IdEstabelecimentoNavigation).WithMany(p => p.HorarioFuncionamentos)
                .HasForeignKey(d => d.IdEstabelecimento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HorarioFuncionamento_Estabelecimento");
        });

        modelBuilder.Entity<InteressePerfil>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("InteressePerfil", "social");

            entity.HasIndex(e => e.IdHashtag, "IX_InteressePerfil_Hashtag");

            entity.HasIndex(e => e.IdPerfil, "IX_InteressePerfil_Perfil");

            entity.Property(e => e.DataVinculo)
                .HasDefaultValueSql("(getdate())", "DF_InteressePerfil_Data")
                .HasColumnName("dataVinculo");
            entity.Property(e => e.IdHashtag).HasColumnName("idHashtag");
            entity.Property(e => e.IdPerfil).HasColumnName("idPerfil");
            entity.Property(e => e.Origem)
                .HasDefaultValue((byte)1, "DF_InteressePerfil_Origem")
                .HasColumnName("origem");
            entity.Property(e => e.StatusInteresse)
                .HasDefaultValue((byte)1, "DF_InteressePerfil_statusInteresse")
                .HasColumnName("statusInteresse");

            entity.HasOne(d => d.IdHashtagNavigation).WithMany()
                .HasForeignKey(d => d.IdHashtag)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InteressePerfil_Hashtag");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany()
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InteressePerfil_Perfil");
        });

        modelBuilder.Entity<LinkExterno>(entity =>
        {
            entity.HasKey(e => e.IdLink);

            entity.ToTable("LinkExterno", "business");

            entity.HasIndex(e => new { e.IdEstabelecimento, e.IdTipoLink }, "UQ_Link_Estabelecimento_Tipo")
                .IsUnique()
                .HasFilter("([idEstabelecimento] IS NOT NULL)");

            entity.HasIndex(e => new { e.IdPerfil, e.IdTipoLink }, "UQ_Link_Perfil_Tipo")
                .IsUnique()
                .HasFilter("([idPerfil] IS NOT NULL)");

            entity.Property(e => e.IdLink)
                .ValueGeneratedNever()
                .HasColumnName("idLink");
            entity.Property(e => e.IdEstabelecimento).HasColumnName("idEstabelecimento");
            entity.Property(e => e.IdPerfil).HasColumnName("idPerfil");
            entity.Property(e => e.IdTipoLink).HasColumnName("idTipoLink");
            entity.Property(e => e.LinkExternoUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("linkExternoUrl");
            entity.Property(e => e.Ordem)
                .HasDefaultValue((byte)1, "DF_LinkExterno_ordem")
                .HasColumnName("ordem");

            entity.HasOne(d => d.IdEstabelecimentoNavigation).WithMany(p => p.LinkExternos)
                .HasForeignKey(d => d.IdEstabelecimento)
                .HasConstraintName("FK_LinkExterno_idEstabelecimento");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany(p => p.LinkExternos)
                .HasForeignKey(d => d.IdPerfil)
                .HasConstraintName("FK_LinkExterno_idPerfil");

            entity.HasOne(d => d.IdTipoLinkNavigation).WithMany(p => p.LinkExternos)
                .HasForeignKey(d => d.IdTipoLink)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LinkExterno_TipoLink");
        });

        modelBuilder.Entity<LoginUsuario>(entity =>
        {
            entity.HasKey(e => e.IdLoginUsuario);

            entity.ToTable("LoginUsuario", "auth");

            entity.Property(e => e.IdLoginUsuario)
                .ValueGeneratedNever()
                .HasColumnName("idLoginUsuario");
            entity.Property(e => e.DataAcao)
                .HasDefaultValueSql("(getdate())", "DF_LoginUsuario_Data")
                .HasColumnName("dataAcao");
            entity.Property(e => e.DescricaoAcao)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descricaoAcao");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.TipoAcao)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tipoAcao");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.LoginUsuarios)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoginUsuario_Usuario");
        });

        modelBuilder.Entity<Midium>(entity =>
        {
            entity.HasKey(e => e.IdMidia);

            entity.ToTable("Midia", "social");

            entity.HasIndex(e => e.IdEstabelecimento, "IX_Midia_Estabelecimento");

            entity.HasIndex(e => e.IdPublicacao, "IX_Midia_Publicacao");

            entity.HasIndex(e => e.IdRoleItem, "IX_Midia_RoleItem");

            entity.Property(e => e.IdMidia)
                .ValueGeneratedNever()
                .HasColumnName("idMidia");
            entity.Property(e => e.IdEstabelecimento).HasColumnName("idEstabelecimento");
            entity.Property(e => e.IdPublicacao).HasColumnName("idPublicacao");
            entity.Property(e => e.IdRoleItem).HasColumnName("idRoleItem");
            entity.Property(e => e.MidiaUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("midiaUrl");
            entity.Property(e => e.Ordem).HasColumnName("ordem");
            entity.Property(e => e.StatusMidia)
                .HasDefaultValue((byte)1, "DF_Midia_statusMidia")
                .HasColumnName("statusMidia");
            entity.Property(e => e.TextoAlt)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("textoAlt");

            entity.HasOne(d => d.IdEstabelecimentoNavigation).WithMany(p => p.Midia)
                .HasForeignKey(d => d.IdEstabelecimento)
                .HasConstraintName("FK_Midia_Estabelecimento");

            entity.HasOne(d => d.IdPublicacaoNavigation).WithMany(p => p.Midia)
                .HasForeignKey(d => d.IdPublicacao)
                .HasConstraintName("FK_Midia_Publicacao");

            entity.HasOne(d => d.IdRoleItemNavigation).WithMany(p => p.Midia)
                .HasForeignKey(d => d.IdRoleItem)
                .HasConstraintName("FK_Midia_RoleItem");
        });

        modelBuilder.Entity<ModeracaoFila>(entity =>
        {
            entity.HasKey(e => e.IdModeracao).HasName("PK_Moderacao");

            entity.ToTable("ModeracaoFila", "operation");

            entity.Property(e => e.IdModeracao)
                .ValueGeneratedNever()
                .HasColumnName("idModeracao");
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())", "DF_ModeracaoFila_dataCriacao")
                .HasColumnName("dataCriacao");
            entity.Property(e => e.IdComentarioAlvo).HasColumnName("idComentarioAlvo");
            entity.Property(e => e.IdEstabelecimentoAlvo).HasColumnName("idEstabelecimentoAlvo");
            entity.Property(e => e.IdModeradorResponsavel).HasColumnName("idModeradorResponsavel");
            entity.Property(e => e.IdPerfilAlvo).HasColumnName("idPerfilAlvo");
            entity.Property(e => e.IdPublicacaoAlvo).HasColumnName("idPublicacaoAlvo");
            entity.Property(e => e.MotivoIa)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("motivoIA");
            entity.Property(e => e.ScoreIa)
                .HasColumnType("decimal(3, 2)")
                .HasColumnName("scoreIA");
            entity.Property(e => e.StatusModificacao)
                .HasDefaultValue((byte)1, "DF_ModeracaoFila_statusModificacao")
                .HasColumnName("statusModificacao");

            entity.HasOne(d => d.IdComentarioAlvoNavigation).WithMany(p => p.ModeracaoFilas)
                .HasForeignKey(d => d.IdComentarioAlvo)
                .HasConstraintName("FK_Moderacao_Comentario");

            entity.HasOne(d => d.IdEstabelecimentoAlvoNavigation).WithMany(p => p.ModeracaoFilas)
                .HasForeignKey(d => d.IdEstabelecimentoAlvo)
                .HasConstraintName("FK_Moderacao_Estabelecimento");

            entity.HasOne(d => d.IdModeradorResponsavelNavigation).WithMany(p => p.ModeracaoFilas)
                .HasForeignKey(d => d.IdModeradorResponsavel)
                .HasConstraintName("FK_Moderacao_Usuario");

            entity.HasOne(d => d.IdPerfilAlvoNavigation).WithMany(p => p.ModeracaoFilas)
                .HasForeignKey(d => d.IdPerfilAlvo)
                .HasConstraintName("FK_Moderacao_Perfil");

            entity.HasOne(d => d.IdPublicacaoAlvoNavigation).WithMany(p => p.ModeracaoFilas)
                .HasForeignKey(d => d.IdPublicacaoAlvo)
                .HasConstraintName("FK_Moderacao_Publicacao");
        });

        modelBuilder.Entity<Notificacao>(entity =>
        {
            entity.HasKey(e => e.IdNotificacao);

            entity.ToTable("Notificacao", "operation");

            entity.HasIndex(e => e.IdPerfilDestino, "IX_Notificacao_idPerfilDestino");

            entity.Property(e => e.IdNotificacao)
                .ValueGeneratedNever()
                .HasColumnName("idNotificacao");
            entity.Property(e => e.DataLeitura)
                .HasDefaultValueSql("(getdate())", "DF_Notificacao_DataLeitura")
                .HasColumnName("dataLeitura");
            entity.Property(e => e.DataNotificacao)
                .HasDefaultValueSql("(getdate())", "DF_Notificacao_Data")
                .HasColumnName("dataNotificacao");
            entity.Property(e => e.IdConquista).HasColumnName("idConquista");
            entity.Property(e => e.IdEvento).HasColumnName("idEvento");
            entity.Property(e => e.IdPerfilDestino).HasColumnName("idPerfilDestino");
            entity.Property(e => e.IdPublicacao).HasColumnName("idPublicacao");
            entity.Property(e => e.Lida)
                .HasDefaultValue(false, "DF_Notificacao_Lida")
                .HasColumnName("lida");
            entity.Property(e => e.Mensagem)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("mensagem");

            entity.HasOne(d => d.IdConquistaNavigation).WithMany(p => p.Notificacaos)
                .HasForeignKey(d => d.IdConquista)
                .HasConstraintName("FK_Notificacao_Conquista");

            entity.HasOne(d => d.IdEventoNavigation).WithMany(p => p.Notificacaos)
                .HasForeignKey(d => d.IdEvento)
                .HasConstraintName("FK_Notificacao_Evento");

            entity.HasOne(d => d.IdPerfilDestinoNavigation).WithMany(p => p.Notificacaos)
                .HasForeignKey(d => d.IdPerfilDestino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notificacao_Perfil");

            entity.HasOne(d => d.IdPublicacaoNavigation).WithMany(p => p.Notificacaos)
                .HasForeignKey(d => d.IdPublicacao)
                .HasConstraintName("FK_Notificacao_Publicacao");
        });

        modelBuilder.Entity<Papel>(entity =>
        {
            entity.HasKey(e => e.IdPapel);

            entity.ToTable("Papel", "auth");

            entity.HasIndex(e => e.NomePapel, "UQ_Papel_Nome").IsUnique();

            entity.Property(e => e.IdPapel).HasColumnName("idPapel");
            entity.Property(e => e.NomePapel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nomePapel");
            entity.Property(e => e.StatusPapel)
                .HasDefaultValue((byte)1, "DF_Papel_statusPapel")
                .HasColumnName("statusPapel");
        });

        modelBuilder.Entity<PapelPermissao>(entity =>
        {
            entity.HasKey(e => new { e.IdPapel, e.IdPermissao });

            entity.ToTable("PapelPermissao", "auth");

            entity.Property(e => e.IdPapel).HasColumnName("idPapel");
            entity.Property(e => e.IdPermissao).HasColumnName("idPermissao");
            entity.Property(e => e.DataVinculo)
                .HasDefaultValueSql("(getdate())", "DF_PapelPermissao_Data")
                .HasColumnName("dataVinculo");

            entity.HasOne(d => d.IdPapelNavigation).WithMany(p => p.PapelPermissaos)
                .HasForeignKey(d => d.IdPapel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PapelPermissao_Papel");

            entity.HasOne(d => d.IdPermissaoNavigation).WithMany(p => p.PapelPermissaos)
                .HasForeignKey(d => d.IdPermissao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PapelPermissao_Permissao");
        });

        modelBuilder.Entity<Perfil>(entity =>
        {
            entity.HasKey(e => e.IdPerfil);

            entity.ToTable("Perfil", "account");

            entity.HasIndex(e => e.IdUsuario, "UQ_Perfil_Usuario").IsUnique();

            entity.Property(e => e.IdPerfil)
                .ValueGeneratedNever()
                .HasColumnName("idPerfil");
            entity.Property(e => e.Biografia)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("biografia");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.ImagemPerfilUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("imagemPerfilUrl");
            entity.Property(e => e.QuantidadeConquistas).HasColumnName("quantidadeConquistas");
            entity.Property(e => e.StatusPerfil)
                .HasDefaultValue((byte)1, "DF_Perfil_statusPerfil")
                .HasColumnName("statusPerfil");
            entity.Property(e => e.TipoAssinatura)
                .HasDefaultValue((byte)1, "DF_Perfil_tipoAssinatura")
                .HasColumnName("tipoAssinatura");

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Perfil)
                .HasForeignKey<Perfil>(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Perfil_Usuario");
        });

        modelBuilder.Entity<PerfilConquistum>(entity =>
        {
            entity.HasKey(e => new { e.IdPerfil, e.IdConquista });

            entity.ToTable("PerfilConquista", "gamification");

            entity.Property(e => e.IdPerfil).HasColumnName("idPerfil");
            entity.Property(e => e.IdConquista).HasColumnName("idConquista");
            entity.Property(e => e.DataConquista)
                .HasDefaultValueSql("(getdate())", "DF_PerfilConquista_Data")
                .HasColumnName("dataConquista");

            entity.HasOne(d => d.IdConquistaNavigation).WithMany(p => p.PerfilConquista)
                .HasForeignKey(d => d.IdConquista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PerfilConquista_Conquista");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany(p => p.PerfilConquista)
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PerfilConquista_Perfil");
        });

        modelBuilder.Entity<PerfilProgresso>(entity =>
        {
            entity.HasKey(e => e.IdPerfil);

            entity.ToTable("PerfilProgresso", "gamification");

            entity.HasIndex(e => e.ProgressoTotal, "IX_PerfilProgresso_ProgressoGeral");

            entity.Property(e => e.IdPerfil)
                .ValueGeneratedNever()
                .HasColumnName("idPerfil");
            entity.Property(e => e.DataAtualizacao)
                .HasDefaultValueSql("(getdate())", "DF_PerfilProgresso_Data")
                .HasColumnName("dataAtualizacao");
            entity.Property(e => e.ProgressoNivel)
                .HasDefaultValue(1, "DF_PerfilProgresso_Nivel")
                .HasColumnName("progressoNivel");
            entity.Property(e => e.ProgressoTotal).HasColumnName("progressoTotal");

            entity.HasOne(d => d.IdPerfilNavigation).WithOne(p => p.PerfilProgresso)
                .HasForeignKey<PerfilProgresso>(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PerfilProgresso_Perfil");
        });

        modelBuilder.Entity<Permissao>(entity =>
        {
            entity.HasKey(e => e.IdPermissao);

            entity.ToTable("Permissao", "auth");

            entity.HasIndex(e => e.ChavePermissao, "UQ_Permissao_Chave").IsUnique();

            entity.Property(e => e.IdPermissao).HasColumnName("idPermissao");
            entity.Property(e => e.ChavePermissao)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("chavePermissao");
            entity.Property(e => e.DescricaoPermissao)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descricaoPermissao");
        });

        modelBuilder.Entity<Plano>(entity =>
        {
            entity.HasKey(e => e.IdPlano);

            entity.ToTable("Plano", "commerce");

            entity.Property(e => e.IdPlano).HasColumnName("idPlano");
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descricao");
            entity.Property(e => e.DuracaoDias).HasColumnName("duracaoDias");
            entity.Property(e => e.NomePlano)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nomePlano");
            entity.Property(e => e.StatusPlano)
                .HasDefaultValue((byte)1, "DF_Plano_statusPlano")
                .HasColumnName("statusPlano");
            entity.Property(e => e.Valor)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("valor");
        });

        modelBuilder.Entity<Publicacao>(entity =>
        {
            entity.HasKey(e => e.IdPublicacao);

            entity.ToTable("Publicacao", "social");

            entity.HasIndex(e => e.IdPerfil, "IX_Publicacao_Perfil");

            entity.Property(e => e.IdPublicacao)
                .ValueGeneratedNever()
                .HasColumnName("idPublicacao");
            entity.Property(e => e.DataPublicacao)
                .HasDefaultValueSql("(getdate())", "DF_Publicacao_Data")
                .HasColumnName("dataPublicacao");
            entity.Property(e => e.IdPerfil).HasColumnName("idPerfil");
            entity.Property(e => e.Privada).HasColumnName("privada");
            entity.Property(e => e.QuantidadeCurtidas).HasColumnName("quantidadeCurtidas");
            entity.Property(e => e.StatusPublicacao)
                .HasDefaultValue((byte)1, "DF_Publicacao_statusPublicacao")
                .HasColumnName("statusPublicacao");

            entity.HasOne(d => d.IdPerfilNavigation).WithMany(p => p.Publicacaos)
                .HasForeignKey(d => d.IdPerfil)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Publicacao_Perfil");
        });

        modelBuilder.Entity<PublicacaoEstatistica>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PublicacaoEstatistica", "social");

            entity.Property(e => e.IdPublicacao).HasColumnName("idPublicacao");
            entity.Property(e => e.QuantidadeComentarios)
                .HasDefaultValue(0L, "DF_quantidadeComentarios")
                .HasColumnName("quantidadeComentarios");
            entity.Property(e => e.QuantidadeCurtidas)
                .HasDefaultValue(0L, "DF_quantidadeCurtidas")
                .HasColumnName("quantidadeCurtidas");

            entity.HasOne(d => d.IdPublicacaoNavigation).WithMany()
                .HasForeignKey(d => d.IdPublicacao)
                .HasConstraintName("FK_Estatistica_Publicacao");
        });

        modelBuilder.Entity<PublicacaoHashtag>(entity =>
        {
            entity.HasKey(e => new { e.IdPublicacao, e.IdHashtag });

            entity.ToTable("PublicacaoHashtag", "social");

            entity.HasIndex(e => e.IdHashtag, "IX_PublicacaoHashtag_Hashtag");

            entity.HasIndex(e => e.IdPublicacao, "IX_PublicacaoHashtag_Publicacao");

            entity.Property(e => e.IdPublicacao).HasColumnName("idPublicacao");
            entity.Property(e => e.IdHashtag).HasColumnName("idHashtag");
            entity.Property(e => e.DataVinculo)
                .HasDefaultValueSql("(getdate())", "DF_PublicacaoHashtag_Data")
                .HasColumnName("dataVinculo");

            entity.HasOne(d => d.IdHashtagNavigation).WithMany(p => p.PublicacaoHashtags)
                .HasForeignKey(d => d.IdHashtag)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PublicacaoHashtag_Hashtag");

            entity.HasOne(d => d.IdPublicacaoNavigation).WithMany(p => p.PublicacaoHashtags)
                .HasForeignKey(d => d.IdPublicacao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PublicacaoHashtag_Publicacao");
        });

        modelBuilder.Entity<Relacionamento>(entity =>
        {
            entity.HasKey(e => new { e.IdSeguidor, e.IdSeguido });

            entity.ToTable("Relacionamento", "account");

            entity.HasIndex(e => new { e.IdSeguido, e.IdSeguidor }, "IX_Relacionamento_Seguido");

            entity.Property(e => e.IdSeguidor).HasColumnName("idSeguidor");
            entity.Property(e => e.IdSeguido).HasColumnName("idSeguido");
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())", "DF_Relacionamento_Data")
                .HasColumnName("dataCriacao");

            entity.HasOne(d => d.IdSeguidoNavigation).WithMany(p => p.RelacionamentoIdSeguidoNavigations)
                .HasForeignKey(d => d.IdSeguido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Relacionamento_Seguido");

            entity.HasOne(d => d.IdSeguidorNavigation).WithMany(p => p.RelacionamentoIdSeguidorNavigations)
                .HasForeignKey(d => d.IdSeguidor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Relacionamento_Seguidor");
        });

        modelBuilder.Entity<RoleItem>(entity =>
        {
            entity.HasKey(e => e.IdRoleItem);

            entity.ToTable("RoleItem");

            entity.HasIndex(e => e.IdEstabelecimento, "IX_RoleItem_Estabelecimento");

            entity.HasIndex(e => new { e.IdRolePublicacao, e.Ordenacao }, "IX_RoleItem_Ordenacao");

            entity.HasIndex(e => e.IdRolePublicacao, "IX_RoleItem_RolePublicacao");

            entity.HasIndex(e => new { e.IdRolePublicacao, e.Ordenacao }, "UQ_RoleItem_Ordenacao").IsUnique();

            entity.Property(e => e.IdRoleItem)
                .ValueGeneratedNever()
                .HasColumnName("idRoleItem");
            entity.Property(e => e.Avaliacao)
                .HasColumnType("decimal(3, 2)")
                .HasColumnName("avaliacao");
            entity.Property(e => e.DataVisita)
                .HasDefaultValueSql("(getdate())", "DF_RoleItem_Data")
                .HasColumnName("dataVisita");
            entity.Property(e => e.Descricao)
                .HasMaxLength(500)
                .HasColumnName("descricao");
            entity.Property(e => e.IdEstabelecimento).HasColumnName("idEstabelecimento");
            entity.Property(e => e.IdEvento).HasColumnName("idEvento");
            entity.Property(e => e.IdRolePublicacao).HasColumnName("idRolePublicacao");
            entity.Property(e => e.Ordenacao).HasColumnName("ordenacao");
            entity.Property(e => e.StatusRoleItem)
                .HasDefaultValue((byte)1, "DF_RoleItem_statusRoleItem")
                .HasColumnName("statusRoleItem");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .HasColumnName("titulo");

            entity.HasOne(d => d.IdEstabelecimentoNavigation).WithMany(p => p.RoleItems)
                .HasForeignKey(d => d.IdEstabelecimento)
                .HasConstraintName("FK_RoleItem_Estabelecimento");

            entity.HasOne(d => d.IdEventoNavigation).WithMany(p => p.RoleItems)
                .HasForeignKey(d => d.IdEvento)
                .HasConstraintName("FK_RoleItem_Evento");

            entity.HasOne(d => d.IdRolePublicacaoNavigation).WithMany(p => p.RoleItems)
                .HasForeignKey(d => d.IdRolePublicacao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RoleItem_RolePublicacao");
        });

        modelBuilder.Entity<RoleItemDetalhe>(entity =>
        {
            entity.HasKey(e => e.IdRoleItem);

            entity.ToTable("RoleItemDetalhe", "social");

            entity.Property(e => e.IdRoleItem)
                .ValueGeneratedNever()
                .HasColumnName("idRoleItem");
            entity.Property(e => e.Descricao)
                .HasMaxLength(2000)
                .HasColumnName("descricao");
            entity.Property(e => e.FoiGratuito)
                .HasDefaultValue(false, "DF_RoleItemDetalhe_foiGratuito")
                .HasColumnName("foiGratuito");
            entity.Property(e => e.NivelLotacao).HasColumnName("nivelLotacao");
            entity.Property(e => e.ValorGasto)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("valorGasto");

            entity.HasOne(d => d.IdRoleItemNavigation).WithOne(p => p.RoleItemDetalhe)
                .HasForeignKey<RoleItemDetalhe>(d => d.IdRoleItem)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RoleItemDetalhe_idRoleItem");
        });

        modelBuilder.Entity<RolePublicacao>(entity =>
        {
            entity.HasKey(e => e.IdRolePublicacao);

            entity.ToTable("RolePublicacao", "social");

            entity.HasIndex(e => e.IdPublicacao, "IX_RolePublicacao_Publicacao");

            entity.HasIndex(e => e.IdPublicacao, "UQ_RolePublicacao_Publicacao").IsUnique();

            entity.Property(e => e.IdRolePublicacao)
                .ValueGeneratedNever()
                .HasColumnName("idRolePublicacao");
            entity.Property(e => e.Descricao)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("descricao");
            entity.Property(e => e.IdPublicacao).HasColumnName("idPublicacao");
            entity.Property(e => e.StatusRolePublicacao)
                .HasDefaultValue((byte)1, "DF_RolePublicacao_statusRolePublicacao")
                .HasColumnName("statusRolePublicacao");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("titulo");

            entity.HasOne(d => d.IdPublicacaoNavigation).WithOne(p => p.RolePublicacao)
                .HasForeignKey<RolePublicacao>(d => d.IdPublicacao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolePublicacao_Publicacao");
        });

        modelBuilder.Entity<Silenciamento>(entity =>
        {
            entity.HasKey(e => new { e.IdSilenciador, e.IdSilenciado });

            entity.ToTable("Silenciamento", "account");

            entity.Property(e => e.IdSilenciador).HasColumnName("idSilenciador");
            entity.Property(e => e.IdSilenciado).HasColumnName("idSilenciado");
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())", "DF_Silenciamento_Data")
                .HasColumnName("dataCriacao");

            entity.HasOne(d => d.IdSilenciadoNavigation).WithMany(p => p.SilenciamentoIdSilenciadoNavigations)
                .HasForeignKey(d => d.IdSilenciado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Silenciamento_Silenciado");

            entity.HasOne(d => d.IdSilenciadorNavigation).WithMany(p => p.SilenciamentoIdSilenciadorNavigations)
                .HasForeignKey(d => d.IdSilenciador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Silenciamento_Silenciador");
        });

        modelBuilder.Entity<Telefone>(entity =>
        {
            entity.HasKey(e => e.IdTelefone);

            entity.ToTable("Telefone", "account");

            entity.HasIndex(e => new { e.Ddd, e.Numero }, "IX_Telefone_Numero");

            entity.HasIndex(e => e.IdUsuario, "IX_Telefone_idUsuario");

            entity.HasIndex(e => new { e.Ddi, e.Ddd, e.Numero }, "UQ_Telefone_Ativo")
                .IsUnique()
                .HasFilter("([verificado]=(1))");

            entity.HasIndex(e => new { e.Ddi, e.Ddd, e.Numero }, "UQ_Telefone_NumeroUnico").IsUnique();

            entity.Property(e => e.IdTelefone)
                .ValueGeneratedNever()
                .HasColumnName("idTelefone");
            entity.Property(e => e.Ddd)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ddd");
            entity.Property(e => e.Ddi)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("55", "DF_Telefone_DDI")
                .HasColumnName("ddi");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.Numero)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("numero");
            entity.Property(e => e.StatusTelefone)
                .HasDefaultValue((byte)1, "DF_Telefone_statusTelefone")
                .HasColumnName("statusTelefone");
            entity.Property(e => e.TipoTelefone)
                .HasDefaultValue((byte)1, "DF_Telefone_Tipo")
                .HasColumnName("tipoTelefone");
            entity.Property(e => e.Verificado).HasColumnName("verificado");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Telefones)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Telefone_Usuario");
        });

        modelBuilder.Entity<TermoAceiteUsuario>(entity =>
        {
            entity.HasKey(e => new { e.IdUsuario, e.IdTermo });

            entity.ToTable("TermoAceiteUsuario", "auth");

            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.IdTermo).HasColumnName("idTermo");
            entity.Property(e => e.DataAceite)
                .HasDefaultValueSql("(getdate())", "DF_TermoAceiteUsuario_Data")
                .HasColumnName("dataAceite");

            entity.HasOne(d => d.IdTermoNavigation).WithMany(p => p.TermoAceiteUsuarios)
                .HasForeignKey(d => d.IdTermo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TermoAceiteUsuario_TermoUso");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.TermoAceiteUsuarios)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TermoAceiteUsuario_Usuario");
        });

        modelBuilder.Entity<TermoUso>(entity =>
        {
            entity.HasKey(e => e.IdTermo);

            entity.ToTable("TermoUso", "auth");

            entity.HasIndex(e => e.Versao, "UQ_TermoUso_Versao").IsUnique();

            entity.Property(e => e.IdTermo).HasColumnName("idTermo");
            entity.Property(e => e.Conteudo).HasColumnName("conteudo");
            entity.Property(e => e.DataPublicacao)
                .HasDefaultValueSql("(getdate())", "DF_TermoUso_DataPublicacao")
                .HasColumnName("dataPublicacao");
            entity.Property(e => e.Obrigatorio)
                .HasDefaultValue(true, "DF_TermoUso_Obrigatorio")
                .HasColumnName("obrigatorio");
            entity.Property(e => e.Versao)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("versao");
        });

        modelBuilder.Entity<TipoLink>(entity =>
        {
            entity.HasKey(e => e.IdTipoLink).HasName("PK_TipoLink_Link");

            entity.ToTable("TipoLink", "business");

            entity.Property(e => e.IdTipoLink).HasColumnName("idTipoLink");
            entity.Property(e => e.IconeUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("iconeUrl");
            entity.Property(e => e.NomeTipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nomeTipo");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);

            entity.ToTable("Usuario", "auth");

            entity.HasIndex(e => e.Nickname, "IX_Usuario_Nickname");

            entity.HasIndex(e => e.Email, "UQ_Usuario_Email").IsUnique();

            entity.HasIndex(e => e.Nickname, "UQ_Usuario_Nickname").IsUnique();

            entity.Property(e => e.IdUsuario)
                .ValueGeneratedNever()
                .HasColumnName("idUsuario");
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())", "DF_Usuario_Data")
                .HasColumnName("dataCriacao");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.HashSenha)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("hashSenha");
            entity.Property(e => e.Nickname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nickname");
            entity.Property(e => e.StatusUsuario)
                .HasDefaultValue((byte)1, "DF_Usuario_statusUsuario")
                .HasColumnName("statusUsuario");
            entity.Property(e => e.Verificado).HasColumnName("verificado");
        });

        modelBuilder.Entity<UsuarioPapel>(entity =>
        {
            entity.HasKey(e => new { e.IdUsuario, e.IdPapel });

            entity.ToTable("UsuarioPapel", "auth");

            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.IdPapel).HasColumnName("idPapel");
            entity.Property(e => e.DataVinculo)
                .HasDefaultValueSql("(getdate())", "DF_UsuarioPapel_Data")
                .HasColumnName("dataVinculo");

            entity.HasOne(d => d.IdPapelNavigation).WithMany(p => p.UsuarioPapels)
                .HasForeignKey(d => d.IdPapel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioPapel_Papel");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.UsuarioPapels)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioPapel_Usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
