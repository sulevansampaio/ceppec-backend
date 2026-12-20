using Ceppec.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ceppec.Infrastructure.Database.Configurations;

public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("produtos");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.Sku).HasColumnName("sku").IsRequired().HasMaxLength(100);
        builder.Property(p => p.Nome).HasColumnName("nome").IsRequired().HasMaxLength(200);
        builder.Property(p => p.DescricaoCurta).HasColumnName("descricao_curta").HasMaxLength(500);
        builder.Property(p => p.Descricao).HasColumnName("descricao");
        builder.Property(p => p.Categoria).HasColumnName("categoria").IsRequired();
        builder.Property(p => p.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(p => p.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(p => p.AtualizadoEm).HasColumnName("atualizado_em");
        builder.Property(p => p.DeletadoEm).HasColumnName("deletado_em");
        builder.Property(p => p.InformacaoNutricionalPlaceholder).HasColumnName("informacao_nutricional_placeholder");

        builder.HasIndex(p => p.Sku).IsUnique().HasDatabaseName("ix_produtos_sku");
        builder.HasIndex(p => p.Ativo).HasDatabaseName("ix_produtos_ativo");
        builder.HasIndex(p => p.DeletadoEm).HasDatabaseName("ix_produtos_deletado_em").HasFilter("deletado_em IS NOT NULL");

        // Soft delete: excluir produtos deletados por padrão
        builder.HasQueryFilter(p => p.DeletadoEm == null);

        builder.HasOne(p => p.InformacaoNutricional)
            .WithOne()
            .HasForeignKey<InformacaoNutricional>(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class GramaturaConfiguration : IEntityTypeConfiguration<Gramatura>
{
    public void Configure(EntityTypeBuilder<Gramatura> builder)
    {
        builder.ToTable("gramaturas");
        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id).HasColumnName("id");
        builder.Property(g => g.ProdutoId).HasColumnName("produto_id").IsRequired();
        builder.Property(g => g.Nome).HasColumnName("nome").IsRequired().HasMaxLength(50);
        builder.Property(g => g.PesoGrama).HasColumnName("peso_grama").IsRequired();
        builder.Property(g => g.Preco).HasColumnName("preco").IsRequired().HasColumnType("numeric(10,2)");
        builder.Property(g => g.Ativo).HasColumnName("ativo").IsRequired();

        builder.HasIndex(g => g.ProdutoId).HasDatabaseName("ix_gramaturas_produto_id");
        builder.HasIndex(g => g.Ativo).HasDatabaseName("ix_gramaturas_ativo");
    }
}

public class ProdutoFotoConfiguration : IEntityTypeConfiguration<ProdutoFoto>
{
    public void Configure(EntityTypeBuilder<ProdutoFoto> builder)
    {
        builder.ToTable("produto_fotos");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).HasColumnName("id");
        builder.Property(f => f.ProdutoId).HasColumnName("produto_id").IsRequired();
        builder.Property(f => f.Caminho).HasColumnName("caminho").IsRequired().HasMaxLength(500);
        builder.Property(f => f.Legenda).HasColumnName("legenda").HasMaxLength(200);
        builder.Property(f => f.Ordem).HasColumnName("ordem").IsRequired();
        builder.Property(f => f.Tipo).HasColumnName("tipo").IsRequired();
        builder.Property(f => f.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(f => f.ProdutoId).HasDatabaseName("ix_produto_fotos_produto_id");
    }
}

public class InformacaoNutricionalConfiguration : IEntityTypeConfiguration<InformacaoNutricional>
{
    public void Configure(EntityTypeBuilder<InformacaoNutricional> builder)
    {
        builder.ToTable("informacoes_nutricionais");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id");
        builder.Property(i => i.ProdutoId).HasColumnName("produto_id").IsRequired();
        builder.Property(i => i.PorcaoGrama).HasColumnName("porcao_grama").IsRequired();
        builder.Property(i => i.Calorias).HasColumnName("calorias").HasColumnType("numeric(10,2)");
        builder.Property(i => i.CarboidratosG).HasColumnName("carboidratos_g").HasColumnType("numeric(10,2)");
        builder.Property(i => i.ProteinasG).HasColumnName("proteinas_g").HasColumnType("numeric(10,2)");
        builder.Property(i => i.GordurasG).HasColumnName("gorduras_g").HasColumnType("numeric(10,2)");
        builder.Property(i => i.GordurasSaturadasG).HasColumnName("gorduras_saturadas_g").HasColumnType("numeric(10,2)");
        builder.Property(i => i.FibraG).HasColumnName("fibra_g").HasColumnType("numeric(10,2)");
        builder.Property(i => i.SodioMg).HasColumnName("sodio_mg").HasColumnType("numeric(10,2)");
        builder.Property(i => i.PercentualVDCalorias).HasColumnName("percentual_vd_calorias").HasColumnType("numeric(10,2)");
        builder.Property(i => i.EhPlaceholder).HasColumnName("eh_placeholder").IsRequired();
        builder.Property(i => i.AtualizadoEm).HasColumnName("atualizado_em").IsRequired();

        builder.HasIndex(i => i.ProdutoId).IsUnique().HasDatabaseName("ix_informacoes_nutricionais_produto_id");
    }
}
