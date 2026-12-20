using Ceppec.Domain.Common;

namespace Ceppec.Application.Abstractions.Storage;

public interface IImageProcessingService
{
    /// <summary>Valida, redimensiona e converte para WebP, retornando os dados de cada tamanho.</summary>
    Task<ImageProcessamentoResultado> ProcessarAsync(
        Stream imagemOriginal,
        string nomeOriginal,
        CancellationToken cancellationToken = default);
}

public sealed class ImageProcessamentoResultado
{
    public string NomeOriginal { get; init; } = string.Empty;
    public string ContentType { get; init; } = "image/webp";
    public IReadOnlyDictionary<TipoTamanhoImagem, ImagemProcessada> Tamanhos { get; init; } = new Dictionary<TipoTamanhoImagem, ImagemProcessada>();
}

public sealed class ImagemProcessada
{
    public TipoTamanhoImagem Tipo { get; init; }
    public Stream Dados { get; init; } = Stream.Null;
    public long TamanhoBytes { get; init; }
    public int Largura { get; init; }
    public int Altura { get; init; }
}
