using Ceppec.Application.Abstractions.Data;
using Ceppec.Domain.Conteudo;
using Ceppec.Domain.Media;
using Ceppec.Domain.Parceiros;
using Ceppec.Domain.Pedidos;
using Ceppec.Domain.Products;
using Ceppec.Domain.Users;
using Ceppec.Infrastructure.Database.Configurations;
using Ceppec.Infrastructure.DomainEvents;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Ceppec.Infrastructure.Database;

public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    IDomainEventsDispatcher domainEventsDispatcher)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<EnderecoUsuario> EnderecosUsuarios { get; set; }
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Gramatura> Gramaturas { get; set; }
    public DbSet<ProdutoFoto> ProdutoFotos { get; set; }
    public DbSet<InformacaoNutricional> InformacoesNutricionais { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<ItemPedido> ItensPedido { get; set; }
    public DbSet<Pagamento> Pagamentos { get; set; }
    public DbSet<IdempotenciaChave> Idempotencias { get; set; }
    public DbSet<Noticia> Noticias { get; set; }
    public DbSet<Receita> Receitas { get; set; }
    public DbSet<AvaliacaoConteudo> AvaliacoesConteudo { get; set; }
    public DbSet<Parceiro> Parceiros { get; set; }
    public DbSet<ArquivoMidia> ArquivosMidia { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        modelBuilder.HasDefaultSchema("public");
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        List<IDomainEvent> domainEvents = ExtractDomainEvents();
        int result = await base.SaveChangesAsync(cancellationToken);
        await PublishDomainEventsAsync(domainEvents);
        return result;
    }

    private async Task PublishDomainEventsAsync(IEnumerable<IDomainEvent> domainEvents)
    {
        await domainEventsDispatcher.DispatchAsync(domainEvents);
    }

    private List<IDomainEvent> ExtractDomainEvents()
    {
        return ChangeTracker
            .Entries<Entity>()
            .Select(e => e.Entity)
            .SelectMany(entity =>
            {
                var events = entity.DomainEvents;
                entity.ClearDomainEvents();
                return events;
            })
            .ToList();
    }
}
