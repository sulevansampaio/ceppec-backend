using Ceppec.Application.Abstractions.Email;
using Microsoft.Extensions.Logging;

namespace Ceppec.Infrastructure.Email;

internal sealed class EmailSender : IEmailSender
{
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(ILogger<EmailSender> logger) => _logger = logger;

    public Task EnviarAsync(string para, string assunto, string corpo, bool html = false, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("E-mail (demo) para {Para} - Assunto: {Assunto}", para, assunto);
        return Task.CompletedTask;
    }

    public Task EnviarBoasVindasAsync(string para, string nome, CancellationToken cancellationToken = default)
        => EnviarAsync(para, "Bem-vindo ao CEPPEC", $"Olá {nome}, bem-vindo à loja do Cerrado!");

    public Task EnviarConfirmacaoPedidoAsync(string para, string nome, string numeroPedido, CancellationToken cancellationToken = default)
        => EnviarAsync(para, "Pedido confirmado", $"Olá {nome}, seu pedido {numeroPedido} foi recebido.");
}
