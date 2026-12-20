using Ceppec.Domain.Pedidos;
using Ceppec.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ceppec.Infrastructure.Database.Configurations;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("pedidos");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(p => p.Numero).HasColumnName("numero").IsRequired().HasMaxLength(50);
        builder.Property(p => p.Status).HasColumnName("status").IsRequired();
        builder.Property(p => p.Total).HasColumnName("total").HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(p => p.FormaPagamento).HasColumnName("forma_pagamento");
        builder.Property(p => p.TipoEntrega).HasColumnName("tipo_entrega").IsRequired();
        builder.Property(p => p.EnderecoEntregaCep).HasColumnName("endereco_cep").HasMaxLength(10);
        builder.Property(p => p.EnderecoEntregaLogradouro).HasColumnName("endereco_logradouro").HasMaxLength(200);
        builder.Property(p => p.EnderecoEntregaNumero).HasColumnName("endereco_numero").HasMaxLength(20);
        builder.Property(p => p.EnderecoEntregaComplemento).HasColumnName("endereco_complemento").HasMaxLength(100);
        builder.Property(p => p.EnderecoEntregaBairro).HasColumnName("endereco_bairro").HasMaxLength(100);
        builder.Property(p => p.EnderecoEntregaCidade).HasColumnName("endereco_cidade").HasMaxLength(100);
        builder.Property(p => p.EnderecoEntregaUf).HasColumnName("endereco_uf").HasMaxLength(2);
        builder.Property(p => p.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(p => p.AtualizadoEm).HasColumnName("atualizado_em");
        builder.Property(p => p.ConcluidoEm).HasColumnName("concluido_em");

        builder.HasIndex(p => p.UsuarioId).HasDatabaseName("ix_pedidos_usuario_id");
        builder.HasIndex(p => p.Numero).IsUnique().HasDatabaseName("ix_pedidos_numero");
        builder.HasIndex(p => p.Status).HasDatabaseName("ix_pedidos_status");
    }
}

public class ItemPedidoConfiguration : IEntityTypeConfiguration<ItemPedido>
{
    public void Configure(EntityTypeBuilder<ItemPedido> builder)
    {
        builder.ToTable("itens_pedido");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id");
        builder.Property(i => i.PedidoId).HasColumnName("pedido_id").IsRequired();
        builder.Property(i => i.ProdutoId).HasColumnName("produto_id").IsRequired();
        builder.Property(i => i.GramaturaId).HasColumnName("gramatura_id").IsRequired();
        builder.Property(i => i.Quantidade).HasColumnName("quantidade").IsRequired();
        builder.Property(i => i.PrecoUnitario).HasColumnName("preco_unitario").HasColumnType("numeric(10,2)").IsRequired();

        builder.HasIndex(i => i.PedidoId).HasDatabaseName("ix_itens_pedido_pedido_id");
        builder.HasIndex(i => i.ProdutoId).HasDatabaseName("ix_itens_pedido_produto_id");
    }
}

public class PagamentoConfiguration : IEntityTypeConfiguration<Pagamento>
{
    public void Configure(EntityTypeBuilder<Pagamento> builder)
    {
        builder.ToTable("pagamentos");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.PedidoId).HasColumnName("pedido_id").IsRequired();
        builder.Property(p => p.GatewayTransactionId).HasColumnName("gateway_transaction_id").HasMaxLength(200);
        builder.Property(p => p.Metodo).HasColumnName("metodo").IsRequired();
        builder.Property(p => p.Status).HasColumnName("status").IsRequired();
        builder.Property(p => p.Valor).HasColumnName("valor").HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(p => p.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(p => p.AtualizadoEm).HasColumnName("atualizado_em");

        builder.HasIndex(p => p.PedidoId).HasDatabaseName("ix_pagamentos_pedido_id");
        builder.HasIndex(p => p.GatewayTransactionId).HasDatabaseName("ix_pagamentos_gateway_transaction_id").HasFilter("gateway_transaction_id IS NOT NULL");
    }
}

public class IdempotenciaChaveConfiguration : IEntityTypeConfiguration<IdempotenciaChave>
{
    public void Configure(EntityTypeBuilder<IdempotenciaChave> builder)
    {
        builder.ToTable("idempotencias");
        builder.HasKey(i => i.Chave);
        builder.Property(i => i.Chave).HasColumnName("chave").IsRequired().HasMaxLength(200);
        builder.Property(i => i.PayloadHash).HasColumnName("payload_hash").IsRequired().HasMaxLength(128);
        builder.Property(i => i.RespostaJson).HasColumnName("resposta_json");
        builder.Property(i => i.StatusCode).HasColumnName("status_code").IsRequired();
        builder.Property(i => i.CriadoEm).HasColumnName("criado_em").IsRequired();
        builder.Property(i => i.ExpiraEm).HasColumnName("expira_em").IsRequired();

        builder.HasIndex(i => i.ExpiraEm).HasDatabaseName("ix_idempotencias_expira_em");
    }
}
