using System.Reflection;
using Ceppec.Application;
using Ceppec.Infrastructure;
using Ceppec.Web.Api;
using Ceppec.Web.Api.Endpoints;
using Ceppec.Web.Api.Extensions;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfig) =>
    loggerConfig.ReadFrom.Configuration(context.Configuration));

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "CEPPEC - Loja Virtual do Cerrado";
        document.Info.Description = "API da loja virtual do CEPPEC (Centro de Produção, Pesquisa e Capacitação do Cerrado)";
        document.Info.Version = "v1";
        return Task.CompletedTask;
    });
});

builder.Services
    .AddApplication()
    .AddPresentation()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddObservability(builder.Configuration, builder.Environment.ApplicationName);

builder.Services.AddRateLimitingInternal(builder.Configuration);

// CORS por ambiente: front em produção, localhost em dev.
builder.Services.AddCors(options =>
{
    options.AddPolicy("CeppecCors", policy =>
    {
        string[] origens = builder.Environment.IsDevelopment()
            ? new[] { "http://localhost:3000", "https://localhost:3000" }
            : new[] { configurationOrigem(builder.Configuration) };

        policy
            .WithOrigins(origens)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddEndpoints(Assembly.GetExecutingAssembly());

// Regionalização pt-BR
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var cultura = new System.Globalization.CultureInfo("pt-BR");
    options.DefaultRequestCulture = new RequestCulture(cultura);
    options.SupportedCultures = [cultura];
    options.SupportedUICultures = [cultura];
});

WebApplication app = builder.Build();

app.MapEndpoints();
app.MapOpenApi();

app.UseCors("CeppecCors");

var locOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;
app.UseRequestLocalization(locOptions);

if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("CEPPEC - API");
        options.WithTheme(ScalarTheme.DeepSpace);
        options.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
    app.ApplyMigrations();
}

app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.UseRequestContextLogging();
app.UseSerilogRequestLogging();
app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

await app.RunAsync();

static string configurationOrigem(IConfiguration configuration)
{
    var origem = configuration["Cors:Origem"];
    return string.IsNullOrWhiteSpace(origem) ? "https://ceppec.org.br" : origem;
}

namespace Ceppec.Web.Api
{
    public partial class Program;
}
