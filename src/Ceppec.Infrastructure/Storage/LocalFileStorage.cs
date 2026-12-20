using Ceppec.Application.Abstractions.Storage;
using Ceppec.Domain.Common;

namespace Ceppec.Infrastructure.Storage;

internal sealed class LocalFileStorage : IFileStorage
{
    private readonly string _raiz;

    public LocalFileStorage(string raiz)
    {
        _raiz = raiz;
        Directory.CreateDirectory(_raiz);
    }

    public Task<string> SaveAsync(
        string entityTipo,
        Guid? entidadeId,
        TipoTamanhoImagem tipo,
        Stream arquivo,
        string nomeOriginal,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        string pasta = Path.Combine(_raiz, entityTipo, entidadeId?.ToString() ?? "sem-entidade", tipo.ToString().ToLowerInvariant());
        Directory.CreateDirectory(pasta);

        string nomeArquivo = $"{Guid.NewGuid():N}.webp";
        string caminhoCompleto = Path.Combine(pasta, nomeArquivo);
        string caminhoRelativo = Path.Combine(entityTipo, entidadeId?.ToString() ?? "sem-entidade", tipo.ToString().ToLowerInvariant(), nomeArquivo)
            .Replace("\\", "/");

        using var fs = File.Create(caminhoCompleto);
        arquivo.CopyTo(fs);

        return Task.FromResult(caminhoRelativo);
    }

    public string GetPublicUrl(string caminho)
    {
        if (string.IsNullOrWhiteSpace(caminho)) return string.Empty;
        return $"/media/{caminho}";
    }

    public Task<bool> ExistsAsync(string caminho, CancellationToken cancellationToken = default)
    {
        string caminhoCompleto = Path.Combine(_raiz, caminho.Replace("/", Path.DirectorySeparatorChar.ToString()));
        return Task.FromResult(File.Exists(caminhoCompleto));
    }

    public Task DeleteAsync(string caminho, CancellationToken cancellationToken = default)
    {
        string caminhoCompleto = Path.Combine(_raiz, caminho.Replace("/", Path.DirectorySeparatorChar.ToString()));
        if (File.Exists(caminhoCompleto)) File.Delete(caminhoCompleto);
        return Task.CompletedTask;
    }
}
