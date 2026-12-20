namespace Ceppec.Application.Pedidos;

public sealed class PedidoDto
{
    public Guid Id { get; init; }
    public string Numero { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public string FormaPagamento { get; init; } = string.Empty;
    public string TipoEntrega { get; init; } = string.Empty;
    public DateTime CriadoEm { get; init; }
    public List<ItemPedidoDto> Itens { get; init; } = [];
}

public sealed class ItemPedidoDto
{
    public Guid Id { get; init; }
    public Guid ProdutoId { get; init; }
    public Guid GramaturaId { get; init; }
    public string ProdutoNome { get; init; } = string.Empty;
    public string GramaturaNome { get; init; } = string.Empty;
    public int Quantidade { get; init; }
    public decimal PrecoUnitario { get; init; }
    public decimal Subtotal { get; init; }
}

public sealed class AdicionarItemCarrinhoRequest
{
    public Guid ProdutoId { get; set; }
    public Guid GramaturaId { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
}

public sealed class FinalizarCheckoutRequest
{
    public int FormaPagamento { get; set; }
    public int TipoEntrega { get; set; }
    public string? Cep { get; set; }
    public string? Logradouro { get; set; }
    public string? Numero { get; set; }
    public string? Complemento { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Uf { get; set; }
}

public sealed class ConfirmarPagamentoRequest
{
    public string NumeroPedido { get; set; } = string.Empty;
}
