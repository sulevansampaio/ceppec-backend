namespace Ceppec.Infrastructure.Authorization;

public static class PermissionProvider
{
    public const string Clientes = "Clientes";
    public const string Pedidos = "Pedidos";
    public const string Produtos = "Produtos";
    public const string Conteudo = "Conteudo";
    public const string Parceiros = "Parceiros";
    public const string Admin = "Admin";

    public static readonly string[] Todos =
    {
        Clientes, Pedidos, Produtos, Conteudo, Parceiros, Admin
    };
}
