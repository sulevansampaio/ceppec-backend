using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Application.Produtos;
using Ceppec.Web.Api.Endpoints;
using Ceppec.Web.Api.Extensions;
using Ceppec.Web.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace Ceppec.Web.Api.Endpoints.Produtos;

internal sealed class Produtos : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("api/v1/produtos").WithTags(Tags.Produtos);

        grupo.MapGet("", async (
            [FromQuery] bool? ativo,
            IQueryHandler<ListarProdutosQuery, List<ProdutoDto>> handler,
            CancellationToken ct) =>
        {
            var resultado = await handler.Handle(new ListarProdutosQuery(ativo), ct);
            return resultado.Match(Results.Ok, CustomResults.Problem);
        });

        grupo.MapGet("{id:guid}", async (
            Guid id,
            IQueryHandler<ObterProdutoQuery, ProdutoDto?> handler,
            CancellationToken ct) =>
        {
            var resultado = await handler.Handle(new ObterProdutoQuery(id), ct);
            return resultado.Match(
                valor => valor is null ? Results.NotFound() : Results.Ok(valor),
                CustomResults.Problem);
        });

        grupo.MapPost("", async (
            CriarProdutoRequest request,
            ICommandHandler<CriarProdutoCommand, Guid> handler,
            CancellationToken ct) =>
        {
            var comando = new CriarProdutoCommand(request.Sku, request.Nome, request.Categoria, request.DescricaoCurta, request.Descricao);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(id => Results.Created($"/api/v1/produtos/{id}", id), CustomResults.Problem);
        })
        .RequireAuthorization("Admin")
        .WithName("CriarProduto");

        grupo.MapPut("{id:guid}", async (
            Guid id,
            AtualizarProdutoRequest request,
            ICommandHandler<AtualizarProdutoCommand, Unit> handler,
            CancellationToken ct) =>
        {
            var comando = new AtualizarProdutoCommand(id, request.Nome, request.DescricaoCurta, request.Descricao, request.Categoria, request.Ativo);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(Results.NoContent, CustomResults.Problem);
        })
        .RequireAuthorization("Admin");

        grupo.MapPost("{id:guid}/gramaturas", async (
            Guid id,
            [FromBody] AdicionarGramaturaRequest request,
            ICommandHandler<AdicionarGramaturaCommand, Guid> handler,
            CancellationToken ct) =>
        {
            var comando = new AdicionarGramaturaCommand(id, request.Nome, request.PesoGrama, request.Preco, request.Ativo);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(gid => Results.Ok(gid), CustomResults.Problem);
        })
        .RequireAuthorization("Admin");
    }

    public sealed class AdicionarGramaturaRequest
    {
        public string Nome { get; set; } = string.Empty;
        public int PesoGrama { get; set; }
        public decimal Preco { get; set; }
        public bool Ativo { get; set; } = true;
    }
}
