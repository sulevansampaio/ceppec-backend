using Ceppec.Application.Abstractions.Cep;

namespace Ceppec.Infrastructure.Cep;

internal sealed class CepService : ICepService
{
    public Task<CepResultado> BuscarAsync(string cep, CancellationToken cancellationToken = default)
    {
        // IMPLEMENTAÇÃO DEMONSTRATIVA (mock): substituir por integração real (ViaCEP etc.).
        var limpo = new string(cep.Where(char.IsDigit).ToArray());
        if (limpo == "79240000")
            return Task.FromResult(new CepResultado("79240-000", "Rua Principal", string.Empty, "Centro", "Nioaque", "MS", true, null));

        return Task.FromResult(new CepResultado(cep, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, false, "CEP não encontrado (demo)"));
    }
}
