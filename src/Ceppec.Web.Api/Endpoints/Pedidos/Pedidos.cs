using Ceppec.Application.Abstractions.Authentication;
using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Application.Pedidos;
using Ceppec.Web.Api.Endpoints;
using Ceppec.Web.Api.Extensions;
using Ceppec.Web.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using SharedKernel;

namespace Ceppec.Web.Api.Endpoints.Pedidos;

internal sealed class Pedidos : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("api/v1/pedidos").WithTags(Tags.Pedidos).RequireAuthorization();

        grupo.MapPost("carrinho/item", async (
            AdicionarItemCarrinhoRequest request,
            IUserContext userContext,
            ICommandHandler<AdicionarItemCarrinhoCommand, Guid> handler,
            CancellationToken ct) =>
        {
            var comando = new AdicionarItemCarrinhoCommand(userContext.UserId, request.ProdutoId, request.GramaturaId, request.Quantidade, request.PrecoUnitario);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(id => Results.Ok(new { carrinhoId = id }), CustomResults.Problem);
        });

        grupo.MapGet("carrinho", async (
            IUserContext userContext,
            IQueryHandler<ObterCarrinhoAbertoQuery, PedidoDto?> handler,
            CancellationToken ct) =>
        {
            var resultado = await handler.Handle(new ObterCarrinhoAbertoQuery(userContext.UserId), ct);
            return resultado.Match(
                valor => valor is null ? Results.NotFound(new { mensagem = "Carrinho vazio" }) : Results.Ok(valor),
                CustomResults.Problem);
        });

        grupo.MapPost("{id:guid}/checkout", async (
            Guid id,
            FinalizarCheckoutRequest request,
            ICommandHandler<FinalizarCheckoutCommand, Unit> handler,
            CancellationToken ct) =>
        {
            var comando = new FinalizarCheckoutCommand(id, request.FormaPagamento, request.TipoEntrega, request.Cep, request.Logradouro, request.Numero, request.Complemento, request.Bairro, request.Cidade, request.Uf);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithName("FinalizarCheckout");

        grupo.MapGet("", async (
            IUserContext userContext,
            IQueryHandler<ListarPedidosQuery, List<PedidoDto>> handler,
            CancellationToken ct) =>
        {
            var resultado = await handler.Handle(new ListarPedidosQuery(userContext.UserId), ct);
            return resultado.Match(Results.Ok, CustomResults.Problem);
        });

        grupo.MapGet("{id:guid}", async (
            Guid id,
            IUserContext userContext,
            IQueryHandler<ObterPedidoQuery, PedidoDto?> handler,
            CancellationToken ct) =>
        {
            var resultado = await handler.Handle(new ObterPedidoQuery(id, userContext.UserId), ct);
            return resultado.Match(
                valor => valor is null ? Results.NotFound() : Results.Ok(valor),
                CustomResults.Problem);
        });

        grupo.MapPost("{numero}/pagamento/confirmar", async (
            string numero,
            ConfirmarPagamentoRequest request,
            ICommandHandler<ConfirmarPagamentoCommand, Unit> handler,
            CancellationToken ct) =>
        {
            var comando = new ConfirmarPagamentoCommand(request.NumeroPedido ?? numero);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(Results.NoContent, CustomResults.Problem);
        })
        .AllowAnonymous(); // webhook do gateway
    }

    public sealed class AdicionarItemCarrinhoRequest
    {
        public Guid ProdutoId { get; set; }
        public Guid GramaturaId { get; set; }
        public int Quantidade { get; set; } = 1;
        public decimal PrecoUnitario { get; set; }
    }

    public sealed class ConfirmarPagamentoRequest
    {
        public string NumeroPedido { get; set; } = string.Empty;
    }
}
