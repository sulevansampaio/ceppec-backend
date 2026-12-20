using System.Net.Http.Headers;
using System.Net.Http.Json;
using Ceppec.IntegrationTests;

namespace Ceppec.IntegrationTests;

[Collection(nameof(IntegrationTestCollection))]
public abstract class BaseIntegrationTest
{
    protected BaseIntegrationTest(IntegrationTestWebAppFactory factory)
    {
        HttpClient = factory.CreateClient();
    }

    protected HttpClient HttpClient { get; }

    protected sealed record AccessTokens(string AccessToken, string RefreshToken);

    protected static string UniqueEmail() => $"test-{Guid.NewGuid():N}@ceppec.org.br";

    protected async Task<Guid> RegisterUserAsync(string email, string password = "Senha123")
    {
        var request = new { email, senha = password, nome = "Teste", sobrenome = "Usuario" };
        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("api/v1/usuarios", request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Guid>();
    }

    protected async Task<AccessTokens> LoginAsync(string email, string password = "Senha123")
    {
        var request = new { email, senha = password };
        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("api/v1/auth/login", request);
        response.EnsureSuccessStatusCode();
        AccessTokens? tokens = await response.Content.ReadFromJsonAsync<AccessTokens>();
        return tokens!;
    }

    protected async Task<(Guid UserId, AccessTokens Tokens)> RegisterAndLoginAsync()
    {
        string email = UniqueEmail();
        Guid userId = await RegisterUserAsync(email);
        AccessTokens tokens = await LoginAsync(email);
        return (userId, tokens);
    }

    protected void Authenticate(string accessToken)
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }
}
