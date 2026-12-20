using Ceppec.Domain.Conteudo;
using Ceppec.Domain.Media;
using Ceppec.Domain.Pedidos;
using Ceppec.Domain.Parceiros;
using Ceppec.Domain.Products;
using Ceppec.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Ceppec.Application.Abstractions.Data;

public interface IApplicationDbContext
{
    DbSet<Usuario> Usuarios { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<Produto> Produtos { get; }
    DbSet<Gramatura> Gramaturas { get; }
    DbSet<ProdutoFoto> ProdutoFotos { get; }
    DbSet<InformacaoNutricional> InformacoesNutricionais { get; }
    DbSet<Pedido> Pedidos { get; }
    DbSet<ItemPedido> ItensPedido { get; }
    DbSet<Pagamento> Pagamentos { get; }
    DbSet<IdempotenciaChave> Idempotencias { get; }
    DbSet<EnderecoUsuario> EnderecosUsuarios { get; }
    DbSet<Noticia> Noticias { get; }
    DbSet<Receita> Receitas { get; }
    DbSet<AvaliacaoConteudo> AvaliacoesConteudo { get; }
    DbSet<Parceiro> Parceiros { get; }
    DbSet<ArquivoMidia> ArquivosMidia { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
