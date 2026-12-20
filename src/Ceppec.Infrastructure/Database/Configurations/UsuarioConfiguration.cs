using Ceppec.Domain.Common;
using Ceppec.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ceppec.Infrastructure.Database.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");
        builder.Property(u => u.Email).HasColumnName("email").IsRequired().HasMaxLength(200)
            .HasConversion(e => e.Valor, e => new EmailEndereco(e));
        builder.Property(u => u.Nome).HasColumnName("nome").IsRequired().HasMaxLength(100);
        builder.Property(u => u.Sobrenome).HasColumnName("sobrenome").HasMaxLength(100);
        builder.Property(u => u.SenhaHash).HasColumnName("senha_hash").IsRequired();
        builder.Property(u => u.Papel).HasColumnName("papel").IsRequired();
        builder.Property(u => u.Cpf).HasColumnName("cpf").HasMaxLength(14);
        builder.Property(u => u.DataNascimento).HasColumnName("data_nascimento");
        builder.Property(u => u.WhatsApp).HasColumnName("whatsapp").HasMaxLength(30);
        builder.Property(u => u.EmailConfirmado).HasColumnName("email_confirmado").IsRequired();
        builder.Property(u => u.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(u => u.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(u => u.AtualizadoEm).HasColumnName("atualizado_em");

        builder.HasIndex(u => u.Email).IsUnique().HasDatabaseName("ix_usuarios_email");
        builder.HasIndex(u => u.Cpf).IsUnique().HasDatabaseName("ix_usuarios_cpf").HasFilter("cpf IS NOT NULL");
        builder.HasIndex(u => u.Papel).HasDatabaseName("ix_usuarios_papel");
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(r => r.Token).HasColumnName("token").IsRequired().HasMaxLength(500);
        builder.Property(r => r.ExpiraEm).HasColumnName("expira_em").IsRequired();
        builder.Property(r => r.RevogadoEm).HasColumnName("revogado_em");
        builder.Property(r => r.SubstituidoPorToken).HasColumnName("substituido_por_token").HasMaxLength(500);
        builder.Property(r => r.CriadoEm).HasColumnName("criado_em").IsRequired();

        builder.HasIndex(r => r.Token).IsUnique().HasDatabaseName("ix_refresh_tokens_token");
        builder.HasIndex(r => r.UsuarioId).HasDatabaseName("ix_refresh_tokens_usuario_id");
    }
}

public class EnderecoUsuarioConfiguration : IEntityTypeConfiguration<EnderecoUsuario>
{
    public void Configure(EntityTypeBuilder<EnderecoUsuario> builder)
    {
        builder.ToTable("enderecos_usuarios");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(e => e.Cep).HasColumnName("cep").IsRequired().HasMaxLength(10);
        builder.Property(e => e.Logradouro).HasColumnName("logradouro").IsRequired().HasMaxLength(200);
        builder.Property(e => e.Numero).HasColumnName("numero").HasMaxLength(20);
        builder.Property(e => e.Complemento).HasColumnName("complemento").HasMaxLength(100);
        builder.Property(e => e.Bairro).HasColumnName("bairro").IsRequired().HasMaxLength(100);
        builder.Property(e => e.Cidade).HasColumnName("cidade").IsRequired().HasMaxLength(100);
        builder.Property(e => e.Uf).HasColumnName("uf").IsRequired().HasMaxLength(2);
        builder.Property(e => e.Principal).HasColumnName("principal").IsRequired();

        builder.HasIndex(e => e.UsuarioId).HasDatabaseName("ix_enderecos_usuarios_usuario_id");
        builder.HasIndex(e => new { e.UsuarioId, e.Principal }).HasDatabaseName("ix_enderecos_usuarios_usuario_principal");
    }
}
