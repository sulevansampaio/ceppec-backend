using Ceppec.Domain.Common;
using SharedKernel;

namespace Ceppec.Domain.Pedidos;

public sealed class Pedido : Entity
{
    private readonly List<ItemPedido> _itens = [];

    private Pedido() { }

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string Numero { get; private set; } = string.Empty;
    public StatusPedido Status { get; private set; }
    public decimal Total { get; private set; }
    public MetodoPagamento FormaPagamento { get; private set; }
    public TipoEntrega TipoEntrega { get; private set; }
    public string? EnderecoEntregaCep { get; private set; }
    public string? EnderecoEntregaLogradouro { get; private set; }
    public string? EnderecoEntregaNumero { get; private set; }
    public string? EnderecoEntregaComplemento { get; private set; }
    public string? EnderecoEntregaBairro { get; private set; }
    public string? EnderecoEntregaCidade { get; private set; }
    public string? EnderecoEntregaUf { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? AtualizadoEm { get; private set; }
    public DateTime? ConcluidoEm { get; private set; }

    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

    public static Pedido CriarCarrinho(Guid usuarioId)
    {
        if (usuarioId == Guid.Empty) throw new ArgumentException("Usuário inválido", nameof(usuarioId));
        return new Pedido
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Numero = GerarNumero(),
            Status = StatusPedido.Carrinho,
            Total = 0,
            CriadoEm = DateTime.UtcNow
        };
    }

    public void AdicionarItem(Guid produtoId, Guid gramaturaId, int quantidade, decimal precoUnitario)
    {
        if (Status != StatusPedido.Carrinho) throw new InvalidOperationException("Só é possível adicionar itens a um carrinho");
        if (quantidade <= 0) throw new ArgumentException("Quantidade deve ser positiva", nameof(quantidade));
        if (precoUnitario < 0) throw new ArgumentException("Preço não pode ser negativo", nameof(precoUnitario));

        var existente = _itens.FirstOrDefault(i => i.ProdutoId == produtoId && i.GramaturaId == gramaturaId);
        if (existente is not null)
        {
            existente.AtualizarQuantidade(existente.Quantidade + quantidade);
        }
        else
        {
            _itens.Add(ItemPedido.Criar(Id, produtoId, gramaturaId, quantidade, precoUnitario));
        }

        RecalcularTotal();
    }

    public void RemoverItem(Guid itemId)
    {
        if (Status != StatusPedido.Carrinho) throw new InvalidOperationException("Só é possível remover itens de um carrinho");
        var item = _itens.FirstOrDefault(i => i.Id == itemId)
            ?? throw new KeyNotFoundException("Item não encontrado");
        _itens.Remove(item);
        RecalcularTotal();
    }

    public void FinalizarCheckout(
        MetodoPagamento formaPagamento,
        TipoEntrega tipoEntrega,
        string? cep,
        string? logradouro,
        string? numero,
        string? complemento,
        string? bairro,
        string? cidade,
        string? uf)
    {
        if (Status != StatusPedido.Carrinho) throw new InvalidOperationException("Apenas carrinhos podem ser finalizados");
        if (!_itens.Any()) throw new InvalidOperationException("Carrinho vazio");

        FormaPagamento = formaPagamento;
        TipoEntrega = tipoEntrega;

        if (tipoEntrega == TipoEntrega.Envio)
        {
            EnderecoEntregaCep = !string.IsNullOrWhiteSpace(cep) ? cep.Trim() : throw new ArgumentException("CEP é obrigatório para envio", nameof(cep));
            EnderecoEntregaLogradouro = !string.IsNullOrWhiteSpace(logradouro) ? logradouro.Trim() : throw new ArgumentException("Logradouro é obrigatório", nameof(logradouro));
            EnderecoEntregaBairro = !string.IsNullOrWhiteSpace(bairro) ? bairro.Trim() : throw new ArgumentException("Bairro é obrigatório", nameof(bairro));
            EnderecoEntregaCidade = !string.IsNullOrWhiteSpace(cidade) ? cidade.Trim() : throw new ArgumentException("Cidade é obrigatória", nameof(cidade));
            EnderecoEntregaUf = !string.IsNullOrWhiteSpace(uf) ? uf.Trim().ToUpperInvariant() : throw new ArgumentException("UF é obrigatória", nameof(uf));
        }

        EnderecoEntregaNumero = numero?.Trim();
        EnderecoEntregaComplemento = complemento?.Trim();

        Status = StatusPedido.AguardandoPagamento;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void ConfirmarPagamento()
    {
        if (Status != StatusPedido.AguardandoPagamento) throw new InvalidOperationException("Pedido não está aguardando pagamento");
        Status = StatusPedido.Pago;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void IniciarPreparo()
    {
        if (Status != StatusPedido.Pago) throw new InvalidOperationException("Pedido não está pago");
        Status = StatusPedido.Preparando;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void MarcarEnviado()
    {
        if (Status != StatusPedido.Preparando) throw new InvalidOperationException("Pedido não está em preparo");
        Status = StatusPedido.Enviado;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void MarcarEntregue()
    {
        if (Status != StatusPedido.Enviado && Status != StatusPedido.Preparando)
            throw new InvalidOperationException("Pedido não pode ser marcado como entregue neste status");
        Status = StatusPedido.Entregue;
        ConcluidoEm = DateTime.UtcNow;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void Cancelar(string motivo)
    {
        if (Status == StatusPedido.Entregue) throw new InvalidOperationException("Não é possível cancelar pedido entregue");
        if (Status == StatusPedido.Cancelado) throw new InvalidOperationException("Pedido já cancelado");
        Status = StatusPedido.Cancelado;
        AtualizadoEm = DateTime.UtcNow;
    }

    private void RecalcularTotal()
    {
        Total = _itens.Sum(i => i.Subtotal);
    }

    private static string GerarNumero()
    {
        return $"CEP{DateTime.UtcNow:yyyyMMdd}{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }
}

public sealed class ItemPedido : Entity
{
    private ItemPedido() { }

    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public Guid ProdutoId { get; private set; }
    public Guid GramaturaId { get; private set; }
    public int Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public decimal Subtotal => Quantidade * PrecoUnitario;

    public static ItemPedido Criar(Guid pedidoId, Guid produtoId, Guid gramaturaId, int quantidade, decimal precoUnitario)
    {
        if (pedidoId == Guid.Empty) throw new ArgumentException("Pedido inválido", nameof(pedidoId));
        if (produtoId == Guid.Empty) throw new ArgumentException("Produto inválido", nameof(produtoId));
        if (gramaturaId == Guid.Empty) throw new ArgumentException("Gramatura inválida", nameof(gramaturaId));
        if (quantidade <= 0) throw new ArgumentException("Quantidade deve ser positiva", nameof(quantidade));

        return new ItemPedido
        {
            Id = Guid.NewGuid(),
            PedidoId = pedidoId,
            ProdutoId = produtoId,
            GramaturaId = gramaturaId,
            Quantidade = quantidade,
            PrecoUnitario = precoUnitario
        };
    }

    public void AtualizarQuantidade(int quantidade)
    {
        if (quantidade <= 0) throw new ArgumentException("Quantidade deve ser positiva", nameof(quantidade));
        Quantidade = quantidade;
    }
}

public sealed class Pagamento : Entity
{
    public Guid Id { get; set; }
    public Guid PedidoId { get; set; }
    public string? GatewayTransactionId { get; set; }
    public MetodoPagamento Metodo { get; set; }
    public StatusPagamento Status { get; set; }
    public decimal Valor { get; set; }
    public DateTime CriadoEm { get; set; }
    public DateTime? AtualizadoEm { get; set; }
}

public sealed class IdempotenciaChave : Entity
{
    public string Chave { get; set; } = string.Empty;
    public string PayloadHash { get; set; } = string.Empty;
    public string? RespostaJson { get; set; }
    public int StatusCode { get; set; }
    public DateTime CriadoEm { get; set; }
    public DateTime ExpiraEm { get; set; }

    public bool Expirada => DateTime.UtcNow > ExpiraEm;
}
