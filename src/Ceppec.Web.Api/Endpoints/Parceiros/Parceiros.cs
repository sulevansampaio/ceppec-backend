using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Application.Parceiros;
using Ceppec.Web.Api.Endpoints;
using Ceppec.Web.Api.Extensions;
using Ceppec.Web.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace Ceppec.Web.Api.Endpoints.Parceiros;

internal sealed class Parceiros : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/parceiros", async (
            [FromQuery] bool? ativo,
            IQueryHandler<ListarParceirosQuery, List<ParceiroDto>> handler,
            CancellationToken ct) =>
        {
            var resultado = await handler.Handle(new ListarParceirosQuery(ativo), ct);
            return resultado.Match(Results.Ok, CustomResults.Problem);
        }).WithTags(Tags.Parceiros);

        app.MapGroup("api/v1/admin")
            .RequireAuthorization("Admin")
            .MapPost("parceiros", async (
                [FromBody] CriarParceiroRequest request,
                ICommandHandler<CriarParceiroCommand, Guid> handler,
                CancellationToken ct) =>
            {
                var comando = new CriarParceiroCommand(
                    request.Nome, request.Tipo, request.LogoCaminho, request.Site, request.Descricao,
                    request.OrdemExibicao, request.Ativo);
                var resultado = await handler.Handle(comando, ct);
                return resultado.Match(id => Results.Created($"/api/v1/parceiros/{id}", id), CustomResults.Problem);
            }).WithTags(Tags.Parceiros);
    }

    public sealed class CriarParceiroRequest
    {
        public string Nome { get; set; } = string.Empty;
        public int Tipo { get; set; }
        public string? LogoCaminho { get; set; }
        public string? Site { get; set; }
        public string? Descricao { get; set; }
        public int OrdemExibicao { get; set; }
        public bool Ativo { get; set; } = true;
    }
}
