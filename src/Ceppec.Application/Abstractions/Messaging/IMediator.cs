using SharedKernel;

namespace Ceppec.Application.Abstractions.Messaging;

/// <summary>
/// Abstração do mediator próprio do desenvolvedor.
/// Programar contra esta interface; quando o pacote do desenvolvedor estiver disponível,
/// basta implementar IMediator nele e registrar no DI. Até lá, uma implementação mínima
/// enxuta é usada (veja Infrastructure ou Web.Api composition root).
/// </summary>
public interface IMediator
{
    Task<TResponse> Send<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default);
    Task Send<TCommand>(TCommand command, CancellationToken cancellationToken = default) where TCommand : ICommand<Unit>;
    Task<TResponse> Send<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default);
}
