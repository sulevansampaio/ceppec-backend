using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Application.Conteudo;
using Ceppec.Web.Api.Endpoints;
using Ceppec.Web.Api.Extensions;
using Ceppec.Web.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace Ceppec.Web.Api.Endpoints.Conteudo;

internal sealed class Conteudo : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // Leitura pública
        app.MapGet("api/v1/noticias", async (
            IQueryHandler<ListarNoticiasQuery, List<ConteudoDto>> handler,
            CancellationToken ct) =>
        {
            var resultado = await handler.Handle(new ListarNoticiasQuery(), ct);
            return resultado.Match(Results.Ok, CustomResults.Problem);
        }).WithTags(Tags.Noticias);

        app.MapGet("api/v1/noticias/{slug}", async (
            string slug,
            IQueryHandler<ObterNoticiaQuery, ConteudoDto?> handler,
            CancellationToken ct) =>
        {
            var resultado = await handler.Handle(new ObterNoticiaQuery(slug), ct);
            return resultado.Match(
                valor => valor is null ? Results.NotFound() : Results.Ok(valor),
                CustomResults.Problem);
        }).WithTags(Tags.Noticias);

        app.MapGet("api/v1/receitas", async (
            IQueryHandler<ListarReceitasQuery, List<ReceitaDto>> handler,
            CancellationToken ct) =>
        {
            var resultado = await handler.Handle(new ListarReceitasQuery(), ct);
            return resultado.Match(Results.Ok, CustomResults.Problem);
        }).WithTags(Tags.Receitas);

        app.MapGet("api/v1/receitas/{slug}", async (
            string slug,
            IQueryHandler<ObterReceitaQuery, ReceitaDto?> handler,
            CancellationToken ct) =>
        {
            var resultado = await handler.Handle(new ObterReceitaQuery(slug), ct);
            return resultado.Match(
                valor => valor is null ? Results.NotFound() : Results.Ok(valor),
                CustomResults.Problem);
        }).WithTags(Tags.Receitas);

        // Admin
        var admin = app.MapGroup("api/v1/admin").RequireAuthorization("Admin");

        admin.MapPost("noticias", async (
            [FromBody] CriarNoticiaRequest request,
            ICommandHandler<CriarNoticiaCommand, Guid> handler,
            CancellationToken ct) =>
        {
            var comando = new CriarNoticiaCommand(request.Titulo, request.Resumo, request.ConteudoHtml, request.FotoCaminho, request.Ativo);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(id => Results.Created($"/api/v1/noticias/{id}", id), CustomResults.Problem);
        }).WithTags(Tags.Noticias);

        admin.MapPut("noticias/{id:guid}", async (
            Guid id,
            [FromBody] AtualizarNoticiaRequest request,
            ICommandHandler<AtualizarNoticiaCommand, Unit> handler,
            CancellationToken ct) =>
        {
            var comando = new AtualizarNoticiaCommand(id, request.Titulo, request.Resumo, request.ConteudoHtml, request.FotoCaminho, request.Ativo);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(Results.NoContent, CustomResults.Problem);
        }).WithTags(Tags.Noticias);

        admin.MapPost("receitas", async (
            [FromBody] CriarReceitaRequest request,
            ICommandHandler<CriarReceitaCommand, Guid> handler,
            CancellationToken ct) =>
        {
            var comando = new CriarReceitaCommand(
                request.Titulo, request.Ingredientes, request.Passos, request.TempoPreparoMinutos,
                request.Porcoes, request.Resumo, request.ConteudoHtml, request.FotoCaminho,
                request.ProdutoRelacionadoId, request.Ativo);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(id => Results.Created($"/api/v1/receitas/{id}", id), CustomResults.Problem);
        }).WithTags(Tags.Receitas);

        app.MapPost("api/v1/conteudo/{id:guid}/avaliacao", async (
            Guid id,
            [FromBody] AvaliacaoRequest request,
            ICommandHandler<AdicionarAvaliacaoCommand, Unit> handler,
            CancellationToken ct) =>
        {
            var comando = new AdicionarAvaliacaoCommand(id, 1, Guid.Empty, request.Nota, request.Comentario);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(Results.Ok, CustomResults.Problem);
        });
    }

    public sealed class CriarNoticiaRequest
    {
        public string Titulo { get; set; } = string.Empty;
        public string? Resumo { get; set; }
        public string? ConteudoHtml { get; set; }
        public string? FotoCaminho { get; set; }
        public bool Ativo { get; set; } = true;
    }

    public sealed class AtualizarNoticiaRequest
    {
        public string Titulo { get; set; } = string.Empty;
        public string? Resumo { get; set; }
        public string? ConteudoHtml { get; set; }
        public string? FotoCaminho { get; set; }
        public bool Ativo { get; set; } = true;
    }

    public sealed class CriarReceitaRequest
    {
        public string Titulo { get; set; } = string.Empty;
        public string[] Ingredientes { get; set; } = [];
        public string[] Passos { get; set; } = [];
        public int TempoPreparoMinutos { get; set; }
        public int Porcoes { get; set; }
        public string? Resumo { get; set; }
        public string? ConteudoHtml { get; set; }
        public string? FotoCaminho { get; set; }
        public Guid? ProdutoRelacionadoId { get; set; }
        public bool Ativo { get; set; } = true;
    }

    public sealed class AvaliacaoRequest
    {
        public int Nota { get; set; }
        public string? Comentario { get; set; }
    }
}
