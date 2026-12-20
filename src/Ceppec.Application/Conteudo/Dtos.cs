namespace Ceppec.Application.Conteudo;

public class ConteudoDto
{
    public Guid Id { get; init; }
    public string Titulo { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Resumo { get; init; }
    public string? ConteudoHtml { get; init; }
    public string? FotoCaminho { get; init; }
    public string? FotoUrl { get; init; }
    public bool Ativo { get; init; }
    public DateTime CriadoEm { get; init; }
    public DateTime? PublicadoEm { get; init; }
    public string Tipo { get; init; } = string.Empty;
}

public sealed class ReceitaDto : ConteudoDto
{
    public string[] Ingredientes { get; init; } = [];
    public string[] Passos { get; init; } = [];
    public int TempoPreparoMinutos { get; init; }
    public int Porcoes { get; init; }
    public Guid? ProdutoRelacionadoId { get; init; }
}

public sealed class AvaliacaoRequest
{
    public int Nota { get; set; }
    public string? Comentario { get; set; }
}
