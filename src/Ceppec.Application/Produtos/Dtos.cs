namespace Ceppec.Application.Produtos;

public sealed class ProdutoDto
{
    public Guid Id { get; init; }
    public string Sku { get; init; } = string.Empty;
    public string Nome { get; init; } = string.Empty;
    public string? DescricaoCurta { get; init; }
    public string? Descricao { get; init; }
    public string Categoria { get; init; } = string.Empty;
    public bool Ativo { get; init; }
    public List<GramaturaDto> Gramaturas { get; init; } = [];
    public List<ProdutoFotoDto> Fotos { get; init; } = [];
    public InformacaoNutricionalDto? Nutricional { get; init; }
}

public sealed class GramaturaDto
{
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public int PesoGrama { get; init; }
    public decimal Preco { get; init; }
    public bool Ativo { get; init; }
}

public sealed class ProdutoFotoDto
{
    public Guid Id { get; init; }
    public string Caminho { get; init; } = string.Empty;
    public string? Legenda { get; init; }
    public int Ordem { get; init; }
    public string Tipo { get; init; } = string.Empty;
    public string? Url { get; init; }
}

public sealed class InformacaoNutricionalDto
{
    public int PorcaoGrama { get; init; }
    public decimal Calorias { get; init; }
    public decimal CarboidratosG { get; init; }
    public decimal ProteinasG { get; init; }
    public decimal GordurasG { get; init; }
    public decimal FibraG { get; init; }
    public decimal SodioMg { get; init; }
    public bool EhPlaceholder { get; init; }
}

public sealed class CriarProdutoRequest
{
    public string Sku { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string? DescricaoCurta { get; set; }
    public string? Descricao { get; set; }
}

public sealed class AtualizarProdutoRequest
{
    public string Nome { get; set; } = string.Empty;
    public string? DescricaoCurta { get; set; }
    public string? Descricao { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public bool Ativo { get; set; }
}
