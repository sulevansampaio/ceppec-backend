using Ceppec.Domain.Common;
using Ceppec.Domain.Pedidos;
using Ceppec.Domain.Products;
using Ceppec.Domain.Users;

namespace Ceppec.Application.UnitTests.Domain;

public class ProdutoTests
{
    [Fact]
    public void Criar_ComDadosValidos_DeveCriarProdutoAtivo()
    {
        var produto = Produto.Criar("SKU-001", "Farinha de Urucu", CategoriaProduto.Farinhas, "Farinha de urucu");

        produto.Id.ShouldNotBe(Guid.Empty);
        produto.Sku.ShouldBe("SKU-001");
        produto.Nome.ShouldBe("Farinha de Urucu");
        produto.Ativo.ShouldBeTrue();
        produto.DeletadoEm.ShouldBeNull();
    }

    [Fact]
    public void Criar_SkuVazio_DeveLancarArgumentException()
    {
        Should.Throw<ArgumentException>(() => Produto.Criar("", "Nome", CategoriaProduto.Farinhas));
    }

    [Fact]
    public void AdicionarGramatura_PesoNegativo_DeveLancarArgumentException()
    {
        var produto = Produto.Criar("SKU-002", "Produto X", CategoriaProduto.Frutos);
        Should.Throw<ArgumentException>(() => produto.AdicionarGramatura("50g", -1, 10));
    }

    [Fact]
    public void SoftDelete_MarcaDeletadoEInativo()
    {
        var produto = Produto.Criar("SKU-003", "Produto Y", CategoriaProduto.Oleos);
        produto.SoftDelete();
        produto.Ativo.ShouldBeFalse();
        produto.DeletadoEm.ShouldNotBeNull();
    }
}

public class UsuarioTests
{
    [Fact]
    public void Cadastrar_ComDadosValidos_DeveCriarUsuarioCliente()
    {
        var hash = new SenhaStub().Hash("Senha123");
        var usuario = Usuario.Cadastrar("joao@ceppec.org.br", hash, "João", "Silva", PapelUsuario.Cliente);

        usuario.Email.Valor.ShouldBe("joao@ceppec.org.br");
        usuario.Nome.ShouldBe("João");
        usuario.Papel.ShouldBe(PapelUsuario.Cliente);
        usuario.Ativo.ShouldBeTrue();
    }

    [Fact]
    public void Cadastrar_EmailInvalido_DeveLancarArgumentException()
    {
        Should.Throw<ArgumentException>(() => Usuario.Cadastrar("email-invalido", "hash", "João", null, PapelUsuario.Cliente));
    }

    [Fact]
    public void AtualizarPerfil_CpfInvalido_DeveLancarArgumentException()
    {
        var hash = new SenhaStub().Hash("Senha123");
        var usuario = Usuario.Cadastrar("joao@ceppec.org.br", hash, "João", null, PapelUsuario.Cliente);
        Should.Throw<ArgumentException>(() => usuario.AtualizarPerfil("João", null, "123", null, null));
    }

    private sealed class SenhaStub : Ceppec.Application.Abstractions.Authentication.IPasswordHasher
    {
        public string Hash(string password) => $"hash-{password}";
        public bool Verify(string password, string passwordHash) => true;
    }
}

public class PedidoTests
{
    [Fact]
    public void CriarCarrinho_DeveEstarVazioEComStatusCarrinho()
    {
        var pedido = Pedido.CriarCarrinho(Guid.NewGuid());
        pedido.Status.ShouldBe(StatusPedido.Carrinho);
        pedido.Itens.ShouldBeEmpty();
        pedido.Total.ShouldBe(0);
    }

    [Fact]
    public void AdicionarItem_DeveIncrementarTotal()
    {
        var pedido = Pedido.CriarCarrinho(Guid.NewGuid());
        pedido.AdicionarItem(Guid.NewGuid(), Guid.NewGuid(), 2, 10m);
        pedido.Total.ShouldBe(20m);
        pedido.Itens.ShouldHaveSingleItem();
    }

    [Fact]
    public void FinalizarCheckout_CarrinhoVazio_DeveLancarInvalidOperation()
    {
        var pedido = Pedido.CriarCarrinho(Guid.NewGuid());
        Should.Throw<InvalidOperationException>(() => pedido.FinalizarCheckout(
            MetodoPagamento.Pix, TipoEntrega.Envio, "79240-000", "Rua X", "10", null, "Centro", "Nioaque", "MS"));
    }
}
