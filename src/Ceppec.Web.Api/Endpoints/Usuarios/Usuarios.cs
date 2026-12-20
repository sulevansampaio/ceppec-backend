using Ceppec.Application.Abstractions.Authentication;
using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Application.Usuarios;
using Ceppec.Web.Api.Endpoints;
using Ceppec.Web.Api.Extensions;
using Ceppec.Web.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace Ceppec.Web.Api.Endpoints.Usuarios;

internal sealed class Usuarios : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("api/v1/usuarios").WithTags(Tags.Usuarios);

        grupo.MapPost("", async (
            [FromBody] RegistrarRequest request,
            ICommandHandler<RegistrarUsuarioCommand, LoginResultado> handler,
            CancellationToken ct) =>
        {
            var comando = new RegistrarUsuarioCommand(
                request.Email, request.Senha, request.Nome, request.Sobrenome, request.Cpf, request.DataNascimento, request.WhatsApp);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(Results.Ok, CustomResults.Problem);
        })
        .AllowAnonymous()
        .WithName("RegistrarUsuario");

        grupo.MapGet("perfil", async (
            IUserContext userContext,
            IQueryHandler<ObterPerfilQuery, PerfilDto> handler,
            CancellationToken ct) =>
        {
            var resultado = await handler.Handle(new ObterPerfilQuery(userContext.UserId), ct);
            return resultado.Match(Results.Ok, CustomResults.Problem);
        })
        .RequireAuthorization();

        grupo.MapPut("perfil", async (
            [FromBody] AtualizarPerfilRequest request,
            IUserContext userContext,
            ICommandHandler<AtualizarPerfilCommand, Unit> handler,
            CancellationToken ct) =>
        {
            var comando = new AtualizarPerfilCommand(userContext.UserId, request.Nome, request.Sobrenome, request.Cpf, request.DataNascimento, request.WhatsApp);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(Results.NoContent, CustomResults.Problem);
        })
        .RequireAuthorization();
    }

    public sealed class RegistrarRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string? Sobrenome { get; set; }
        public string? Cpf { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string? WhatsApp { get; set; }
    }

    public sealed class AtualizarPerfilRequest
    {
        public string Nome { get; set; } = string.Empty;
        public string? Sobrenome { get; set; }
        public string? Cpf { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string? WhatsApp { get; set; }
    }
}
