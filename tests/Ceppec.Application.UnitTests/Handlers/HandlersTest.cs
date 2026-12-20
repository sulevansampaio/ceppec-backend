using Ceppec.Application.Abstractions.Data;
using Ceppec.Application.Produtos;
using Ceppec.Domain.Common;
using Ceppec.Domain.Products;
using Ceppec.Infrastructure.Database;
using Ceppec.Infrastructure.DomainEvents;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Ceppec.Application.UnitTests.Handlers;

public class ListarProdutosHandlerTest
{
    [Fact]
    public async Task DeveRetornarApenasProdutosAtivos()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("ListarProdutosReal")
            .Options;

        await using var db = new ApplicationDbContext(options, Substitute.For<IDomainEventsDispatcher>());
        var produtoB = Produto.Criar("SKU-2", "Produto B", CategoriaProduto.Frutos, "Desc B");
        produtoB.SoftDelete();
        db.Produtos.Add(Produto.Criar("SKU-1", "Produto A", CategoriaProduto.Farinhas, "Desc A"));
        db.Produtos.Add(produtoB);
        await db.SaveChangesAsync();

        var handler = new ListarProdutosHandler(db);
        var resultado = await handler.Handle(new ListarProdutosQuery(true), default);

        resultado.IsSuccess.ShouldBeTrue();
        resultado.Value.ShouldHaveSingleItem();
        resultado.Value[0].Nome.ShouldBe("Produto A");
    }
}

public class CriarProdutoHandlerTest
{
    [Fact]
    public async Task DeveCriarProdutoERetornarId()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("CriarProdutoReal")
            .Options;

        await using var db = new ApplicationDbContext(options, Substitute.For<IDomainEventsDispatcher>());
        var handler = new CriarProdutoHandler(db);

        var resultado = await handler.Handle(
            new CriarProdutoCommand("SKU-N", "Novo", CategoriaProduto.Chas.ToString(), null, null), default);

        resultado.IsSuccess.ShouldBeTrue();
        resultado.Value.ShouldNotBe(Guid.Empty);
        (await db.Produtos.CountAsync()).ShouldBe(1);
    }

    [Fact]
    public async Task SkuDuplicado_DeveRetornarFalha()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("SkuDuplicadoReal")
            .Options;

        await using var db = new ApplicationDbContext(options, Substitute.For<IDomainEventsDispatcher>());
        db.Produtos.Add(Produto.Criar("SKU-DUP", "Existente", CategoriaProduto.Oleos));
        await db.SaveChangesAsync();

        var handler = new CriarProdutoHandler(db);
        var resultado = await handler.Handle(
            new CriarProdutoCommand("SKU-DUP", "Novo", CategoriaProduto.Oleos.ToString(), null, null), default);

        resultado.IsSuccess.ShouldBeFalse();
    }
}
