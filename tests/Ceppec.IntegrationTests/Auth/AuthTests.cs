using System.Net;
using System.Net.Http.Json;

namespace Ceppec.IntegrationTests.Auth;

public class AuthTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task Register_ComDadosValidos_DeveCriarUsuarioERetornarId()
    {
        string email = UniqueEmail();
        var request = new { email, senha = "Senha123", nome = "João", sobrenome = "Silva" };

        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("api/v1/usuarios", request);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        Guid id = await response.Content.ReadFromJsonAsync<Guid>();
        id.ShouldNotBe(Guid.Empty);
    }

    [Fact]
    public async Task Register_EmailDuplicado_DeveRetornarConflict()
    {
        string email = UniqueEmail();
        await RegisterUserAsync(email);

        var request = new { email, senha = "Senha123", nome = "João" };
        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("api/v1/usuarios", request);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Login_ComCredenciaisValidas_DeveRetornarTokens()
    {
        string email = UniqueEmail();
        await RegisterUserAsync(email);

        var request = new { email, senha = "Senha123" };
        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("api/v1/auth/login", request);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var tokens = await response.Content.ReadFromJsonAsync<AccessTokens>();
        tokens!.AccessToken.ShouldNotBeNullOrWhiteSpace();
        tokens.RefreshToken.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_SenhaInvalida_DeveRetornarNãoEncontrado()
    {
        string email = UniqueEmail();
        await RegisterUserAsync(email);

        var request = new { email, senha = "SenhaErrada" };
        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("api/v1/auth/login", request);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
