using Ceppec.Domain.Common;

namespace Ceppec.Application.Abstractions.Payment;

public record PaymentRequest(
    Guid PedidoId,
    decimal Valor,
    MetodoPagamento Metodo,
    string? UrlRetorno,
    string? UrlWebhook,
    Dictionary<string, object>? Metadados = null);

public record PaymentResult(
    bool Sucesso,
    string? GatewayTransactionId,
    StatusPagamento Status,
    string? UrlPagamento,
    string? Erro,
    Dictionary<string, object>? RespostaBruta = null);

public interface IPaymentProvider
{
    Task<PaymentResult> CriarPagamentoAsync(PaymentRequest request, CancellationToken cancellationToken = default);
    Task<PaymentResult> ConsultarPagamentoAsync(string transactionId, CancellationToken cancellationToken = default);
    Task<PaymentResult> ProcessarWebhookAsync(Dictionary<string, object> payload, CancellationToken cancellationToken = default);
}
