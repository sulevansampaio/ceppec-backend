using System.Security.Claims;
using System.Text;
using Ceppec.Application.Abstractions.Authentication;
using Ceppec.Application.Abstractions.Cep;
using Ceppec.Application.Abstractions.Data;
using Ceppec.Application.Abstractions.Email;
using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Application.Abstractions.Payment;
using Ceppec.Application.Abstractions.Shipping;
using Ceppec.Application.Abstractions.Storage;
using Ceppec.Infrastructure.Authentication;
using Ceppec.Infrastructure.Authorization;
using Ceppec.Infrastructure.Cep;
using Ceppec.Infrastructure.Database;
using Ceppec.Infrastructure.DomainEvents;
using Ceppec.Infrastructure.Email;
using Ceppec.Infrastructure.Mediator;
using Ceppec.Infrastructure.Payment;
using Ceppec.Infrastructure.Shipping;
using Ceppec.Infrastructure.Storage;
using Ceppec.Infrastructure.Time;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SharedKernel;

namespace Ceppec.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        AddServices(services, configuration);
        AddDatabase(services, configuration);
        AddHealthChecks(services, configuration);
        AddAuthenticationInternal(services, configuration);
        AddAuthorizationInternal(services);

        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddTransient<IDomainEventsDispatcher, DomainEventsDispatcher>();
        services.AddScoped<Ceppec.Application.Abstractions.Messaging.IMediator, Ceppec.Infrastructure.Mediator.Mediator>();

        string raizMedia = configuration["Storage:Raiz"] ?? "/media";
        services.AddSingleton<IFileStorage>(sp => new LocalFileStorage(raizMedia));
        services.AddScoped<IImageProcessingService, ImageProcessingService>();

        services.AddScoped<IPaymentProvider, MercadoPagoPaymentProvider>();
        services.AddScoped<IShippingProvider, TabelaShippingProvider>();
        services.AddScoped<IEmailSender, EmailSender>();
        services.AddScoped<ICepService, CepService>();

        return services;
    }

    private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("Database");
        services.AddDbContext<ApplicationDbContext>(
            options => options
                .UseNpgsql(connectionString, npgsqlOptions =>
                    npgsqlOptions.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Default))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        return services;
    }

    private static IServiceCollection AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHealthChecks().AddNpgSql(configuration.GetConnectionString("Database")!);
        return services;
    }

    private static IServiceCollection AddAuthenticationInternal(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.RequireHttpsMetadata = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!)),
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, UserContext>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenProvider, TokenProvider>();

        return services;
    }

    private static IServiceCollection AddAuthorizationInternal(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("Admin", p => p.RequireClaim(ClaimTypes.Role, "Admin"));
            options.AddPolicy("Clientes", p => p.RequireClaim(ClaimTypes.Role, "Cliente", "Admin"));
            options.AddPolicy("Pedidos", p => p.RequireClaim(ClaimTypes.Role, "Cliente", "Admin"));
            options.AddPolicy("Produtos", p => p.RequireClaim(ClaimTypes.Role, "Admin"));
            options.AddPolicy("Conteudo", p => p.RequireClaim(ClaimTypes.Role, "Admin"));
            options.AddPolicy("Parceiros", p => p.RequireClaim(ClaimTypes.Role, "Admin"));
        });

        services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();

        return services;
    }
}
