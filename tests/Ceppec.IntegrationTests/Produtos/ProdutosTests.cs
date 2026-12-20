using System.Net;
using System.Net.Http.Json;

namespace Ceppec.IntegrationTests.Produtos;

public class ProdutosTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly Guid ProdutoUrucu = new Guid("11111111-1111-1111-1111-111111111101");
    private static readonly Guid Gramatura50g = new Guid("22222222-2222-2222-2222-222222222101");

    [Fact]
    public async Task ListarProdutos_DeveRetornarOs7ProdutosCadastrados()
    {
        HttpResponseMessage response = await HttpClient.GetAsync("api/v1/produtos");
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var produtos = await response.Content.ReadFromJsonAsync<List<ProdutoDto>>();
        produtos!.ShouldNotBeEmpty();
        produtos.Count.ShouldBe(7);
    }

    [Fact]
    public async Task ObterProduto_DeveRetornarProdutoComGramaturas()
    {
        HttpResponseMessage response = await HttpClient.GetAsync($"api/v1/produtos/{ProdutoUrucu}");
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var produto = await response.Content.ReadFromJsonAsync<ProdutoDto>();
        produto!.Id.ShouldBe(ProdutoUrucu);
        produto.Nome.ShouldNotBeNullOrWhiteSpace();
        produto.Gramaturas.ShouldNotBeEmpty();
    }

    [Fact]
    public async Task ObterProduto_Inexistente_DeveRetornarNotFound()
    {
        HttpResponseMessage response = await HttpClient.GetAsync($"api/v1/produtos/{Guid.NewGuid()}");
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private sealed record ProdutoDto(
        Guid Id, string Sku, string Nome, string? DescricaoCurta, string? Descricao,
        string Categoria, bool Ativo, List<GramaturaDto> Gramaturas, List<ProdutoFotoDto>? Fotos,
        InformacaoNutricionalDto? Nutricional);

    private sealed record GramaturaDto(Guid Id, string Nome, int PesoGrama, decimal Preco, bool Ativo);
    private sealed record ProdutoFotoDto(Guid Id, string Caminho, string? Legenda, int Ordem, string Tipo);
    private sealed record InformacaoNutricionalDto(int PorcaoGrama, bool EhPlaceholder);
}
