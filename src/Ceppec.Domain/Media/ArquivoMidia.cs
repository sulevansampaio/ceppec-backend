using Ceppec.Domain.Common;
using SharedKernel;

namespace Ceppec.Domain.Media;

public sealed class ArquivoMidia : Entity
{
    public Guid Id { get; set; }
    public string Caminho { get; set; } = string.Empty;
    public string NomeOriginal { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long TamanhoBytes { get; set; }
    public int? Largura { get; set; }
    public int? Altura { get; set; }
    public TipoTamanhoImagem Tipo { get; set; }
    public Guid? EntidadeId { get; set; }
    public string? EntidadeTipo { get; set; }
    public DateTime CriadoEm { get; set; }
}
