using Ceppec.Application.Abstractions.Data;
using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Domain.Common;
using Ceppec.Domain.Pedidos;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Ceppec.Application.Pedidos;

public sealed record ListarPedidosQuery(Guid UsuarioId, string? Status = null) : IQuery<List<PedidoDto>>;

public sealed class ListarPedidosHandler : IQueryHandler<ListarPedidosQuery, List<PedidoDto>>
{
    private readonly IApplicationDbContext _db;
    public ListarPedidosHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<List<PedidoDto>>> Handle(ListarPedidosQuery query, CancellationToken ct)
    {
        var queryable = _db.Pedidos
            .Include(p => p.Itens)
            .AsNoTracking()
            .Where(p => p.UsuarioId == query.UsuarioId);

        if (!string.IsNullOrWhiteSpace(query.Status) &&
            Enum.TryParse<StatusPedido>(query.Status, out var status))
            queryable = queryable.Where(p => p.Status == status);

        var pedidos = await queryable
            .OrderByDescending(p => p.CriadoEm)
            .Select(p => new PedidoDto
            {
                Id = p.Id,
                Numero = p.Numero,
                Status = p.Status.ToString(),
                Total = p.Total,
                FormaPagamento = p.FormaPagamento.ToString(),
                TipoEntrega = p.TipoEntrega.ToString(),
                CriadoEm = p.CriadoEm,
                Itens = p.Itens.Select(i => new ItemPedidoDto
                {
                    Id = i.Id,
                    ProdutoId = i.ProdutoId,
                    GramaturaId = i.GramaturaId,
                    ProdutoNome = "",
                    GramaturaNome = "",
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    Subtotal = i.Subtotal
                }).ToList()
            })
            .ToListAsync(ct);

        return SharedKernel.Result.Success(pedidos);
    }
}

public sealed record ObterPedidoQuery(Guid Id, Guid UsuarioId) : IQuery<PedidoDto?>;
public sealed record ObterCarrinhoAbertoQuery(Guid UsuarioId) : IQuery<PedidoDto?>;

public sealed class ObterPedidoHandler : IQueryHandler<ObterPedidoQuery, PedidoDto?>
{
    private readonly IApplicationDbContext _db;
    public ObterPedidoHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<PedidoDto?>> Handle(ObterPedidoQuery query, CancellationToken ct)
    {
        var p = await _db.Pedidos
            .Include(p => p.Itens)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == query.Id && p.UsuarioId == query.UsuarioId, ct);

        if (p is null) return SharedKernel.Result.Failure<PedidoDto?>(SharedKernel.Error.NotFound("Pedido.NaoEncontrado", "Pedido não encontrado"));

        var dto = new PedidoDto
        {
            Id = p.Id,
            Numero = p.Numero,
            Status = p.Status.ToString(),
            Total = p.Total,
            FormaPagamento = p.FormaPagamento.ToString(),
            TipoEntrega = p.TipoEntrega.ToString(),
            CriadoEm = p.CriadoEm,
            Itens = p.Itens.Select(i => new ItemPedidoDto
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                GramaturaId = i.GramaturaId,
                ProdutoNome = "",
                GramaturaNome = "",
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        };

        return SharedKernel.Result.Success<PedidoDto?>(dto);
    }
}

public sealed class ObterCarrinhoAbertoHandler : IQueryHandler<ObterCarrinhoAbertoQuery, PedidoDto?>
{
    private readonly IApplicationDbContext _db;
    public ObterCarrinhoAbertoHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<PedidoDto?>> Handle(ObterCarrinhoAbertoQuery query, CancellationToken ct)
    {
        var p = await _db.Pedidos
            .Include(p => p.Itens)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UsuarioId == query.UsuarioId && p.Status == StatusPedido.Carrinho, ct);

        if (p is null) return SharedKernel.Result.Success<PedidoDto?>(null);

        var dto = new PedidoDto
        {
            Id = p.Id,
            Numero = p.Numero,
            Status = p.Status.ToString(),
            Total = p.Total,
            FormaPagamento = p.FormaPagamento.ToString(),
            TipoEntrega = p.TipoEntrega.ToString(),
            CriadoEm = p.CriadoEm,
            Itens = p.Itens.Select(i => new ItemPedidoDto
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                GramaturaId = i.GramaturaId,
                ProdutoNome = "",
                GramaturaNome = "",
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                Subtotal = i.Subtotal
            }).ToList()
        };

        return SharedKernel.Result.Success<PedidoDto?>(dto);
    }
}

public sealed record AdicionarItemCarrinhoCommand(Guid UsuarioId, Guid ProdutoId, Guid GramaturaId, int Quantidade, decimal PrecoUnitario) : ICommand<Guid>;

public sealed class AdicionarItemCarrinhoHandler : ICommandHandler<AdicionarItemCarrinhoCommand, Guid>
{
    private readonly IApplicationDbContext _db;
    public AdicionarItemCarrinhoHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Guid>> Handle(AdicionarItemCarrinhoCommand command, CancellationToken ct)
    {
        var carrinho = await _db.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.UsuarioId == command.UsuarioId && p.Status == StatusPedido.Carrinho, ct);

        if (carrinho is null)
        {
            carrinho = Pedido.CriarCarrinho(command.UsuarioId);
            _db.Pedidos.Add(carrinho);
            await _db.SaveChangesAsync(ct);
        }

        carrinho.AdicionarItem(command.ProdutoId, command.GramaturaId, command.Quantidade, command.PrecoUnitario);
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(carrinho.Id);
    }
}

public sealed record FinalizarCheckoutCommand(Guid PedidoId, int FormaPagamento, int TipoEntrega, string? Cep, string? Logradouro, string? Numero, string? Complemento, string? Bairro, string? Cidade, string? Uf) : ICommand<Unit>;

public sealed class FinalizarCheckoutHandler : ICommandHandler<FinalizarCheckoutCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    public FinalizarCheckoutHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Unit>> Handle(FinalizarCheckoutCommand command, CancellationToken ct)
    {
        var pedido = await _db.Pedidos.FirstOrDefaultAsync(p => p.Id == command.PedidoId && p.Status == StatusPedido.Carrinho, ct);
        if (pedido is null) return SharedKernel.Result.Failure<Unit>(SharedKernel.Error.NotFound("Pedido.NaoEncontrado", "Pedido não encontrado ou não é um carrinho"));

        if (!Enum.IsDefined(typeof(MetodoPagamento), command.FormaPagamento))
            return SharedKernel.Result.Failure<Unit>(SharedKernel.Error.Problem("Pedido.FormaPagamentoInvalida", "Forma de pagamento inválida"));
        if (!Enum.IsDefined(typeof(TipoEntrega), command.TipoEntrega))
            return SharedKernel.Result.Failure<Unit>(SharedKernel.Error.Problem("Pedido.TipoEntregaInvalida", "Tipo de entrega inválido"));

        var formaPagamento = (MetodoPagamento)command.FormaPagamento;
        var tipoEntrega = (TipoEntrega)command.TipoEntrega;

        pedido.FinalizarCheckout(formaPagamento, tipoEntrega, command.Cep, command.Logradouro, command.Numero, command.Complemento, command.Bairro, command.Cidade, command.Uf);
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(new Unit());
    }
}

public sealed record ConfirmarPagamentoCommand(string NumeroPedido) : ICommand<Unit>;

public sealed class ConfirmarPagamentoHandler : ICommandHandler<ConfirmarPagamentoCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    public ConfirmarPagamentoHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Unit>> Handle(ConfirmarPagamentoCommand command, CancellationToken ct)
    {
        var pedido = await _db.Pedidos.FirstOrDefaultAsync(p => p.Numero == command.NumeroPedido, ct);
        if (pedido is null) return SharedKernel.Result.Failure<Unit>(SharedKernel.Error.NotFound("Pedido.NaoEncontrado", "Pedido não encontrado"));

        pedido.ConfirmarPagamento();
        _db.Pagamentos.Add(new Pagamento
        {
            Id = Guid.NewGuid(),
            PedidoId = pedido.Id,
            Metodo = pedido.FormaPagamento,
            Status = StatusPagamento.Aprovado,
            Valor = pedido.Total,
            CriadoEm = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(new Unit());
    }
}
