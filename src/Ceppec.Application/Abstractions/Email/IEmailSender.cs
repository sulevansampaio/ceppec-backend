namespace Ceppec.Application.Abstractions.Email;

public interface IEmailSender
{
    Task EnviarAsync(string para, string assunto, string corpo, bool html = false, CancellationToken cancellationToken = default);
    Task EnviarBoasVindasAsync(string para, string nome, CancellationToken cancellationToken = default);
    Task EnviarConfirmacaoPedidoAsync(string para, string nome, string numeroPedido, CancellationToken cancellationToken = default);
}
