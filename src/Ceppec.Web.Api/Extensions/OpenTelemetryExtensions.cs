using Npgsql;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Ceppec.Web.Api.Extensions;

internal static class OpenTelemetryExtensions
{
    internal static IServiceCollection AddObservability(
        this IServiceCollection services,
        IConfiguration configuration,
        string serviceName)
    {
        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(serviceName))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddNpgsql())
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation());

        // O exportador OTLP é ativado automaticamente quando OTEL_EXPORTER_OTLP_ENDPOINT
        // está definido (Grafana Tempo, Jaeger, Aspire, etc.).

        // Para usar Grafana + Loki + Prometheus no futuro, descomente os serviços no
        // docker-compose.yml e defina OTEL_EXPORTER_OTLP_ENDPOINT=http://tempo:4317.
        //
        // Exemplo de variáveis de ambiente para Grafana:
        //   OTEL_EXPORTER_OTLP_ENDPOINT=http://tempo:4317
        //   OTEL_EXPORTER_OTLP_PROTOCOL=http/protobuf

        return services;
    }
}
