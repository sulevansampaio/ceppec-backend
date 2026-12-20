namespace Ceppec.Application.Abstractions.Cep;

public record CepResultado(
    string Cep,
    string Logradouro,
    string? Complemento,
    string Bairro,
    string Cidade,
    string Uf,
    bool Encontrado,
    string? Erro);

public interface ICepService
{
    Task<CepResultado> BuscarAsync(string cep, CancellationToken cancellationToken = default);
}
