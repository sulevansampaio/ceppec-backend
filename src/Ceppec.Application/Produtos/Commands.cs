using Ceppec.Application.Abstractions.Data;
using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Domain.Common;
using Ceppec.Domain.Products;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Ceppec.Application.Produtos;

public sealed record CriarProdutoCommand(
    string Sku,
    string Nome,
    string Categoria,
    string? DescricaoCurta,
    string? Descricao) : ICommand<Guid>;

public sealed class CriarProdutoValidator : AbstractValidator<CriarProdutoCommand>
{
    public CriarProdutoValidator()
    {
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Categoria).NotEmpty();
    }
}

public sealed class CriarProdutoHandler : ICommandHandler<CriarProdutoCommand, Guid>
{
    private readonly IApplicationDbContext _db;
    public CriarProdutoHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Guid>> Handle(CriarProdutoCommand command, CancellationToken ct)
    {
        bool existe = await _db.Produtos.AnyAsync(p => p.Sku == command.Sku, ct);
        if (existe) return SharedKernel.Result.Failure<Guid>(SharedKernel.Error.Conflict("Produto.SkuDuplicado", "SKU já cadastrado"));

        if (!Enum.TryParse<CategoriaProduto>(command.Categoria, true, out var categoria))
            return SharedKernel.Result.Failure<Guid>(SharedKernel.Error.Problem("Produto.CategoriaInvalida", "Categoria inválida"));

        var produto = Produto.Criar(command.Sku, command.Nome, categoria, command.DescricaoCurta, command.Descricao);

        // Informação nutricional placeholder (aguardando laudo real)
        var nutricional = InformacaoNutricional.CriarPlaceholder(produto.Id, 100);
        _db.InformacoesNutricionais.Add(nutricional);

        _db.Produtos.Add(produto);
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(produto.Id);
    }
}

public sealed record AtualizarProdutoCommand(
    Guid Id,
    string Nome,
    string? DescricaoCurta,
    string? Descricao,
    string Categoria,
    bool Ativo) : ICommand<Unit>;

public sealed class AtualizarProdutoValidator : AbstractValidator<AtualizarProdutoCommand>
{
    public AtualizarProdutoValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Categoria).NotEmpty();
    }
}

public sealed class AtualizarProdutoHandler : ICommandHandler<AtualizarProdutoCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    public AtualizarProdutoHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Unit>> Handle(AtualizarProdutoCommand command, CancellationToken ct)
    {
        var produto = await _db.Produtos.FirstOrDefaultAsync(p => p.Id == command.Id && p.DeletadoEm == null, ct);
        if (produto is null) return SharedKernel.Result.Failure<Unit>(SharedKernel.Error.NotFound("Produto.NaoEncontrado", "Produto não encontrado"));

        if (!Enum.TryParse<CategoriaProduto>(command.Categoria, true, out var categoria))
            return SharedKernel.Result.Failure<Unit>(SharedKernel.Error.Problem("Produto.CategoriaInvalida", "Categoria inválida"));

        produto.Atualizar(command.Nome, command.DescricaoCurta, command.Descricao, categoria, command.Ativo);
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(new Unit());
    }
}

public sealed record AdicionarGramaturaCommand(
    Guid ProdutoId,
    string Nome,
    int PesoGrama,
    decimal Preco,
    bool Ativo) : ICommand<Guid>;

public sealed class AdicionarGramaturaValidator : AbstractValidator<AdicionarGramaturaCommand>
{
    public AdicionarGramaturaValidator()
    {
        RuleFor(x => x.ProdutoId).NotEmpty();
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PesoGrama).GreaterThan(0);
        RuleFor(x => x.Preco).GreaterThanOrEqualTo(0);
    }
}

public sealed class AdicionarGramaturaHandler : ICommandHandler<AdicionarGramaturaCommand, Guid>
{
    private readonly IApplicationDbContext _db;
    public AdicionarGramaturaHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Guid>> Handle(AdicionarGramaturaCommand command, CancellationToken ct)
    {
        var produto = await _db.Produtos.FirstOrDefaultAsync(p => p.Id == command.ProdutoId && p.DeletadoEm == null, ct);
        if (produto is null) return SharedKernel.Result.Failure<Guid>(SharedKernel.Error.NotFound("Produto.NaoEncontrado", "Produto não encontrado"));

        var gramatura = produto.AdicionarGramatura(command.Nome, command.PesoGrama, command.Preco, command.Ativo);
        _db.Gramaturas.Add(gramatura);
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(gramatura.Id);
    }
}
