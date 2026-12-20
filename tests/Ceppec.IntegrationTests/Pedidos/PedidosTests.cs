using System.Net;
using System.Net.Http.Json;

namespace Ceppec.IntegrationTests.Pedidos;

public class PedidosTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly Guid ProdutoUrucu = new Guid("11111111-1111-1111-1111-111111111101");
    private static readonly Guid Gramatura50g = new Guid("22222222-2222-2222-2222-222222222101");

    [Fact]
    public async Task CarrinhoAdicionarItemEChecar_DevePersistir()
    {
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var request = new { produtoId = ProdutoUrucu, gramaturaId = Gramatura50g, quantidade = 2, precoUnitario = 12m };
        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("api/v1/pedidos/carrinho/item", request);
        createResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var carrinho = await createResponse.Content.ReadFromJsonAsync<CarrinhoDto>();
        carrinho!.CarrinhoId.ShouldNotBe(Guid.Empty);

        HttpResponseMessage getResponse = await HttpClient.GetAsync("api/v1/pedidos/carrinho");
        getResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var carrinhoObtido = await getResponse.Content.ReadFromJsonAsync<CarrinhoDto>();
        carrinhoObtido!.CarrinhoId.ShouldBe(carrinho.CarrinhoId);
    }

    [Fact]
    public async Task Checkout_DeveMudarStatusParaAguardandoPagamento()
    {
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        // Adiciona item ao carrinho
        var itemRequest = new { produtoId = ProdutoUrucu, gramaturaId = Gramatura50g, quantidade = 1, precoUnitario = 12m };
        HttpResponseMessage itemResponse = await HttpClient.PostAsJsonAsync("api/v1/pedidos/carrinho/item", itemRequest);
        itemResponse.EnsureSuccessStatusCode();
        var carrinho = await itemResponse.Content.ReadFromJsonAsync<CarrinhoDto>();

        // Finaliza checkout
        var checkoutRequest = new
        {
            formaPagamento = 1,
            tipoEntrega = 2,
            cep = "79240-000",
            logradouro = "Rua Teste",
            numero = "10",
            bairro = "Centro",
            cidade = "Nioaque",
            uf = "MS"
        };
        HttpResponseMessage checkoutResponse = await HttpClient.PostAsJsonAsync($"api/v1/pedidos/{carrinho!.CarrinhoId}/checkout", checkoutRequest);
        checkoutResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        // Verifica o pedido
        HttpResponseMessage getResponse = await HttpClient.GetAsync($"api/v1/pedidos/{carrinho.CarrinhoId}");
        getResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var pedido = await getResponse.Content.ReadFromJsonAsync<PedidoDto>();
        pedido!.Status.ShouldBe("AguardandoPagamento");
    }

    private sealed record CarrinhoDto(Guid CarrinhoId);
    private sealed record PedidoDto(string Status);
}
