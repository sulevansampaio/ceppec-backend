using Ceppec.Application.Abstractions.Storage;
using Ceppec.Domain.Common;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace Ceppec.Infrastructure.Storage;

internal sealed class ImageProcessingService : IImageProcessingService
{
    private static readonly WebpEncoder Encoder = new() { Quality = 85 };

    public async Task<ImageProcessamentoResultado> ProcessarAsync(
        Stream imagemOriginal,
        string nomeOriginal,
        CancellationToken cancellationToken = default)
    {
        var tamanhos = new Dictionary<TipoTamanhoImagem, ImagemProcessada>();

        using var imagem = await Image.LoadAsync(imagemOriginal, cancellationToken);
        var nomeSemExt = Path.GetFileNameWithoutExtension(nomeOriginal);

        foreach (var tipo in Enum.GetValues<TipoTamanhoImagem>())
        {
            int larguraMax = tipo switch
            {
                TipoTamanhoImagem.Thumb => 300,
                TipoTamanhoImagem.Card => 800,
                TipoTamanhoImagem.Full => 1600,
                _ => 800
            };

            using var saida = new MemoryStream();
            using var clone = imagem.Clone(ctx => ctx
                .Resize(new ResizeOptions
                {
                    Size = new Size(larguraMax, 0),
                    Mode = ResizeMode.Max
                }))
                .Clone(ctx => ctx.BackgroundColor(Color.White));

            await clone.SaveAsync(saida, Encoder, cancellationToken);
            saida.Position = 0;

            tamanhos[tipo] = new ImagemProcessada
            {
                Tipo = tipo,
                Dados = saida,
                TamanhoBytes = saida.Length,
                Largura = clone.Width,
                Altura = clone.Height
            };
        }

        return new ImageProcessamentoResultado
        {
            NomeOriginal = nomeSemExt,
            ContentType = "image/webp",
            Tamanhos = tamanhos
        };
    }
}
