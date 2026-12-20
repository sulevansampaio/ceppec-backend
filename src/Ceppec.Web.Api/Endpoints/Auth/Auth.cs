using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Application.Usuarios;
using Ceppec.Web.Api.Endpoints;
using Ceppec.Web.Api.Extensions;
using Ceppec.Web.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedKernel;

namespace Ceppec.Web.Api.Endpoints.Auth;

internal sealed class Auth : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("api/v1/auth").WithTags(Tags.Auth);

        grupo.MapPost("login", async (
            [FromBody] LoginRequest request,
            ICommandHandler<LoginCommand, LoginResultado> handler,
            CancellationToken ct) =>
        {
            var comando = new LoginCommand(request.Email, request.Senha);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(Results.Ok, CustomResults.Problem);
        })
        .AllowAnonymous()
        .WithName("Login")
        .RequireRateLimiting(RateLimitingPolicies.Authentication);

        grupo.MapPost("refresh", async (
            [FromBody] RefreshRequest request,
            ICommandHandler<RefreshCommand, LoginResultado> handler,
            CancellationToken ct) =>
        {
            var comando = new RefreshCommand(request.RefreshToken);
            var resultado = await handler.Handle(comando, ct);
            return resultado.Match(Results.Ok, CustomResults.Problem);
        })
        .AllowAnonymous()
        .WithName("Refresh")
        .RequireRateLimiting(RateLimitingPolicies.Authentication);
    }

    public sealed class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }

    public sealed class RefreshRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}
