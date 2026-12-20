namespace Ceppec.Application.Abstractions.Shipping;

public record FreteRequest(
    string CepOrigem,
    string CepDestino,
    decimal PesoGrama,
    decimal ValorMercadoria);

public record FreteResult(
    decimal Valor,
    int PrazoDias,
    bool Disponivel,
    string? Erro);

public interface IShippingProvider
{
    Task<FreteResult> CalcularFreteAsync(FreteRequest request, CancellationToken cancellationToken = default);
    bool SuportaCep(string cep);
}
