using Ceppec.Domain.Common;

namespace Ceppec.Application.Abstractions.Storage;

public interface IFileStorage
{
    /// <summary>Salva um arquivo já processado (WebP) e retorna o caminho relativo armazenado no banco.</summary>
    Task<string> SaveAsync(string entityTipo, Guid? entidadeId, TipoTamanhoImagem tipo, Stream arquivo, string nomeOriginal, string contentType, CancellationToken cancellationToken = default);

    /// <summary>Retorna a URL pública para servir o arquivo (via Nginx).</summary>
    string GetPublicUrl(string caminho);

    Task<bool> ExistsAsync(string caminho, CancellationToken cancellationToken = default);
    Task DeleteAsync(string caminho, CancellationToken cancellationToken = default);
}
