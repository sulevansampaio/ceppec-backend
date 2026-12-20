namespace Ceppec.Infrastructure.Authorization;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class HasPermissionAttribute : Attribute
{
    public string Permission { get; }
    public HasPermissionAttribute(string permission) => Permission = permission;
}
