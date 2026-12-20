using Ceppec.Application.Abstractions.Cep;
using Ceppec.Application.Abstractions.Email;
using Ceppec.Application.Abstractions.Payment;
using Ceppec.Application.Abstractions.Shipping;
using Ceppec.Domain.Common;

namespace Ceppec.Infrastructure.Payment;

internal sealed class MercadoPagoPaymentProvider : IPaymentProvider
{
    public Task<PaymentResult> CriarPagamentoAsync(PaymentRequest request, CancellationToken cancellationToken = default)
    {
        // IMPLEMENTAÇÃO DEMONSTRATIVA (mock): substituir pela integração real com Mercado Pago.
        var transactionId = $"mp_demo_{Guid.NewGuid():N}";
        var urlPagamento = $"https://checkout.mercadopago.com/demo/{transactionId}";
        return Task.FromResult(new PaymentResult(
            Sucesso: true,
            GatewayTransactionId: transactionId,
            Status: StatusPagamento.Pendente,
            UrlPagamento: urlPagamento,
            Erro: null,
            RespostaBruta: new Dictionary<string, object> { ["demo"] = true }));
    }

    public Task<PaymentResult> ConsultarPagamentoAsync(string transactionId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new PaymentResult(
            Sucesso: true,
            GatewayTransactionId: transactionId,
            Status: StatusPagamento.Aprovado,
            UrlPagamento: null,
            Erro: null));
    }

    public Task<PaymentResult> ProcessarWebhookAsync(Dictionary<string, object> payload, CancellationToken cancellationToken = default)
    {
        // IMPLEMENTAÇÃO DEMONSTRATIVA (mock): o webhook real deve validar assinatura e id do evento.
        var status = payload.ContainsKey("status") ? payload["status"]?.ToString() : "approved";
        var transactionId = payload.ContainsKey("transaction_id") ? payload["transaction_id"]?.ToString() : Guid.NewGuid().ToString();
        var statusPagamento = status switch
        {
            "approved" => StatusPagamento.Aprovado,
            "rejected" => StatusPagamento.Recusado,
            "refunded" => StatusPagamento.Estorno,
            _ => StatusPagamento.Pendente
        };
        return Task.FromResult(new PaymentResult(
            Sucesso: true,
            GatewayTransactionId: transactionId,
            Status: statusPagamento,
            UrlPagamento: null,
            Erro: null));
    }
}
