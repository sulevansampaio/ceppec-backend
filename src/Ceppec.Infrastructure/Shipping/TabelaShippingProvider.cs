using Ceppec.Application.Abstractions.Shipping;

namespace Ceppec.Infrastructure.Shipping;

internal sealed class TabelaShippingProvider : IShippingProvider
{
    private static readonly Dictionary<string, (decimal Valor, int Prazo)> Tabela = new(StringComparer.OrdinalIgnoreCase)
    {
        // Nioaque/MS e região - valores demonstrativos, substituir por tabela real/frete transportadora
        ["79240-000"] = (0m, 0),   // Nioaque (retirada/local)
        ["79100-000"] = (25m, 2),  // Aquidauana
        ["79000-000"] = (35m, 3),  // Campo Grande
        ["default"]   = (60m, 7)
    };

    public Task<FreteResult> CalcularFreteAsync(FreteRequest request, CancellationToken cancellationToken = default)
    {
        var valor = Tabela.TryGetValue(request.CepDestino, out var regio)
            ? regio
            : Tabela["default"];

        // Retirada em Nioaque é gratuita
        if (request.CepDestino.Equals("79240-000", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(new FreteResult(0, 0, true, null));

        return Task.FromResult(new FreteResult(valor.Valor, valor.Prazo, true, null));
    }

    public bool SuportaCep(string cep) => !string.IsNullOrWhiteSpace(cep);
}
