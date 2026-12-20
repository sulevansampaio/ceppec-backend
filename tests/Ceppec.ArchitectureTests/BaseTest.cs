using System.Reflection;
using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Domain.Users;
using Ceppec.Infrastructure.Database;
using Ceppec.Web.Api;

namespace Ceppec.ArchitectureTests;

public abstract class BaseTest
{
    protected static readonly Assembly DomainAssembly = typeof(Usuario).Assembly;
    protected static readonly Assembly ApplicationAssembly = typeof(ICommand).Assembly;
    protected static readonly Assembly InfrastructureAssembly = typeof(ApplicationDbContext).Assembly;
    protected static readonly Assembly PresentationAssembly = typeof(Program).Assembly;
}
