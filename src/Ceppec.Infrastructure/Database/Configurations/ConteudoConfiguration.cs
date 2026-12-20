using Ceppec.Domain.Common;
using Ceppec.Domain.Conteudo;
using Ceppec.Domain.Media;
using Ceppec.Domain.Parceiros;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ceppec.Infrastructure.Database.Configurations;

public class NoticiaConfiguration : IEntityTypeConfiguration<Noticia>
{
    public void Configure(EntityTypeBuilder<Noticia> builder)
    {
        builder.ToTable("noticias");
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Id).HasColumnName("id");
        builder.Property(n => n.Titulo).HasColumnName("titulo").IsRequired().HasMaxLength(200);
        builder.Property(n => n.Slug).HasColumnName("slug").IsRequired().HasMaxLength(200)
            .HasConversion(s => s.Valor, s => new Slug(s));
        builder.Property(n => n.Resumo).HasColumnName("resumo").HasMaxLength(500);
        builder.Property(n => n.ConteudoHtml).HasColumnName("conteudo_html");
        builder.Property(n => n.FotoCaminho).HasColumnName("foto_caminho").HasMaxLength(500);
        builder.Property(n => n.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(n => n.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(n => n.AtualizadoEm).HasColumnName("atualizado_em");
        builder.Property(n => n.PublicadoEm).HasColumnName("publicado_em");

        builder.HasIndex(n => n.Slug).IsUnique().HasDatabaseName("ix_noticias_slug");
        builder.HasIndex(n => n.Ativo).HasDatabaseName("ix_noticias_ativo");
    }
}

public class ReceitaConfiguration : IEntityTypeConfiguration<Receita>
{
    public void Configure(EntityTypeBuilder<Receita> builder)
    {
        builder.ToTable("receitas");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.Titulo).HasColumnName("titulo").IsRequired().HasMaxLength(200);
        builder.Property(r => r.Slug).HasColumnName("slug").IsRequired().HasMaxLength(200)
            .HasConversion(s => s.Valor, s => new Slug(s));
        builder.Property(r => r.Resumo).HasColumnName("resumo").HasMaxLength(500);
        builder.Property(r => r.ConteudoHtml).HasColumnName("conteudo_html");
        builder.Property(r => r.FotoCaminho).HasColumnName("foto_caminho").HasMaxLength(500);
        builder.Property(r => r.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(r => r.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(r => r.AtualizadoEm).HasColumnName("atualizado_em");
        builder.Property(r => r.PublicadoEm).HasColumnName("publicado_em");
        builder.Property(r => r.Ingredientes).HasColumnName("ingredientes").HasColumnType("jsonb");
        builder.Property(r => r.Passos).HasColumnName("passos").HasColumnType("jsonb");
        builder.Property(r => r.TempoPreparoMinutos).HasColumnName("tempo_preparo_minutos").IsRequired();
        builder.Property(r => r.Porcoes).HasColumnName("porcoes").IsRequired();
        builder.Property(r => r.ProdutoRelacionadoId).HasColumnName("produto_relacionado_id");

        builder.HasIndex(r => r.Slug).IsUnique().HasDatabaseName("ix_receitas_slug");
        builder.HasIndex(r => r.Ativo).HasDatabaseName("ix_receitas_ativo");
        builder.HasIndex(r => r.ProdutoRelacionadoId).HasDatabaseName("ix_receitas_produto_relacionado_id");
    }
}

public class AvaliacaoConteudoConfiguration : IEntityTypeConfiguration<AvaliacaoConteudo>
{
    public void Configure(EntityTypeBuilder<AvaliacaoConteudo> builder)
    {
        builder.ToTable("avaliacoes_conteudo");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.ConteudoId).HasColumnName("conteudo_id").IsRequired();
        builder.Property(a => a.TipoConteudo).HasColumnName("tipo_conteudo").IsRequired();
        builder.Property(a => a.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(a => a.Nota).HasColumnName("nota").IsRequired();
        builder.Property(a => a.Comentario).HasColumnName("comentario").HasMaxLength(1000);
        builder.Property(a => a.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(a => new { a.ConteudoId, a.UsuarioId }).HasDatabaseName("ix_avaliacoes_conteudo_usuario");
    }
}

public class ParceiroConfiguration : IEntityTypeConfiguration<Parceiro>
{
    public void Configure(EntityTypeBuilder<Parceiro> builder)
    {
        builder.ToTable("parceiros");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.Nome).HasColumnName("nome").IsRequired().HasMaxLength(200);
        builder.Property(p => p.Tipo).HasColumnName("tipo").IsRequired();
        builder.Property(p => p.LogoCaminho).HasColumnName("logo_caminho").HasMaxLength(500);
        builder.Property(p => p.Site).HasColumnName("site").HasMaxLength(200);
        builder.Property(p => p.Descricao).HasColumnName("descricao");
        builder.Property(p => p.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(p => p.OrdemExibicao).HasColumnName("ordem_exibicao").IsRequired();
        builder.Property(p => p.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(p => p.Ativo).HasDatabaseName("ix_parceiros_ativo");
    }
}

public class ArquivoMidiaConfiguration : IEntityTypeConfiguration<ArquivoMidia>
{
    public void Configure(EntityTypeBuilder<ArquivoMidia> builder)
    {
        builder.ToTable("arquivos_midia");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.Caminho).HasColumnName("caminho").IsRequired().HasMaxLength(500);
        builder.Property(a => a.NomeOriginal).HasColumnName("nome_original").IsRequired().HasMaxLength(300);
        builder.Property(a => a.ContentType).HasColumnName("content_type").IsRequired().HasMaxLength(100);
        builder.Property(a => a.TamanhoBytes).HasColumnName("tamanho_bytes").IsRequired();
        builder.Property(a => a.Largura).HasColumnName("largura");
        builder.Property(a => a.Altura).HasColumnName("altura");
        builder.Property(a => a.Tipo).HasColumnName("tipo").IsRequired();
        builder.Property(a => a.EntidadeId).HasColumnName("entidade_id");
        builder.Property(a => a.EntidadeTipo).HasColumnName("entidade_tipo").HasMaxLength(50);
        builder.Property(a => a.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(a => new { a.EntidadeTipo, a.EntidadeId }).HasDatabaseName("ix_arquivos_midia_entidade");
    }
}
