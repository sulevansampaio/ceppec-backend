using Ceppec.Application.Abstractions.Data;
using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Domain.Products;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Ceppec.Application.Produtos;

public sealed record ListarProdutosQuery(bool? Ativo = null) : IQuery<List<ProdutoDto>>;

public sealed class ListarProdutosHandler : IQueryHandler<ListarProdutosQuery, List<ProdutoDto>>
{
    private readonly IApplicationDbContext _db;

    public ListarProdutosHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<List<ProdutoDto>>> Handle(
        ListarProdutosQuery query,
        CancellationToken ct)
    {
        var queryable = _db.Produtos
            .Include(p => p.Gramaturas)
            .Include(p => p.Fotos)
            .Include(p => p.InformacaoNutricional)
            .AsNoTracking();

        if (query.Ativo.HasValue)
            queryable = queryable.Where(p => p.Ativo == query.Ativo.Value);

        var produtos = await queryable
            .OrderBy(p => p.Nome)
            .Select(p => new ProdutoDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Nome = p.Nome,
                DescricaoCurta = p.DescricaoCurta,
                Descricao = p.Descricao,
                Categoria = p.Categoria.ToString(),
                Ativo = p.Ativo,
                Gramaturas = p.Gramaturas.Where(g => g.Ativo)
                    .OrderBy(g => g.PesoGrama)
                    .Select(g => new GramaturaDto
                    {
                        Id = g.Id,
                        Nome = g.Nome,
                        PesoGrama = g.PesoGrama,
                        Preco = g.Preco,
                        Ativo = g.Ativo
                    }).ToList(),
                Fotos = p.Fotos.OrderBy(f => f.Ordem)
                    .Select(f => new ProdutoFotoDto
                    {
                        Id = f.Id,
                        Caminho = f.Caminho,
                        Legenda = f.Legenda,
                        Ordem = f.Ordem,
                        Tipo = f.Tipo.ToString()
                    }).ToList(),
                Nutricional = p.InformacaoNutricional != null ? new InformacaoNutricionalDto
                {
                    PorcaoGrama = p.InformacaoNutricional.PorcaoGrama,
                    Calorias = p.InformacaoNutricional.Calorias,
                    CarboidratosG = p.InformacaoNutricional.CarboidratosG,
                    ProteinasG = p.InformacaoNutricional.ProteinasG,
                    GordurasG = p.InformacaoNutricional.GordurasG,
                    FibraG = p.InformacaoNutricional.FibraG,
                    SodioMg = p.InformacaoNutricional.SodioMg,
                    EhPlaceholder = p.InformacaoNutricional.EhPlaceholder
                } : null
            })
            .ToListAsync(ct);

        return SharedKernel.Result.Success(produtos);
    }
}

public sealed record ObterProdutoQuery(Guid Id) : IQuery<ProdutoDto?>;

public sealed class ObterProdutoHandler : IQueryHandler<ObterProdutoQuery, ProdutoDto?>
{
    private readonly IApplicationDbContext _db;
    public ObterProdutoHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<ProdutoDto?>> Handle(ObterProdutoQuery query, CancellationToken ct)
    {
        var p = await _db.Produtos
            .Include(p => p.Gramaturas)
            .Include(p => p.Fotos)
            .Include(p => p.InformacaoNutricional)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == query.Id && p.DeletadoEm == null, ct);

        if (p is null) return SharedKernel.Result.Failure<ProdutoDto?>(SharedKernel.Error.NotFound("Produto.NaoEncontrado", "Produto não encontrado"));

        var dto = new ProdutoDto
        {
            Id = p.Id,
            Sku = p.Sku,
            Nome = p.Nome,
            DescricaoCurta = p.DescricaoCurta,
            Descricao = p.Descricao,
            Categoria = p.Categoria.ToString(),
            Ativo = p.Ativo,
            Gramaturas = p.Gramaturas.Where(g => g.Ativo).OrderBy(g => g.PesoGrama)
                .Select(g => new GramaturaDto { Id = g.Id, Nome = g.Nome, PesoGrama = g.PesoGrama, Preco = g.Preco, Ativo = g.Ativo }).ToList(),
            Fotos = p.Fotos.OrderBy(f => f.Ordem).Select(f => new ProdutoFotoDto
            {
                Id = f.Id, Caminho = f.Caminho, Legenda = f.Legenda, Ordem = f.Ordem, Tipo = f.Tipo.ToString()
            }).ToList(),
            Nutricional = p.InformacaoNutricional != null ? new InformacaoNutricionalDto
            {
                PorcaoGrama = p.InformacaoNutricional.PorcaoGrama, Calorias = p.InformacaoNutricional.Calorias,
                CarboidratosG = p.InformacaoNutricional.CarboidratosG, ProteinasG = p.InformacaoNutricional.ProteinasG,
                GordurasG = p.InformacaoNutricional.GordurasG, FibraG = p.InformacaoNutricional.FibraG,
                SodioMg = p.InformacaoNutricional.SodioMg, EhPlaceholder = p.InformacaoNutricional.EhPlaceholder
            } : null
        };

        return SharedKernel.Result.Success<ProdutoDto?>(dto);
    }
}
