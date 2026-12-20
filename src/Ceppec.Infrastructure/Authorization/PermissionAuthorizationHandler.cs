using System.Security.Claims;
using Ceppec.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace Ceppec.Infrastructure.Authorization;

internal sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (!context.User.Identity?.IsAuthenticated ?? true)
            return Task.CompletedTask;

        var papel = context.User.FindFirst(ClaimTypes.Role)?.Value;
        bool permitido = papel switch
        {
            "Admin" => true,
            "Cliente" => requirement.Permission is PermissionProvider.Clientes or PermissionProvider.Pedidos,
            _ => false
        };

        if (permitido) context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
