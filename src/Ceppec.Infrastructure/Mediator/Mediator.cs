using Ceppec.Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel;

namespace Ceppec.Infrastructure.Mediator;

internal sealed class Mediator : Ceppec.Application.Abstractions.Messaging.IMediator
{
    private readonly IServiceProvider _sp;
    public Mediator(IServiceProvider sp) => _sp = sp;

    public Task<TResponse> Send<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
    {
        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResponse));
        var handler = _sp.GetRequiredService(handlerType);
        var metodo = handlerType.GetMethod("Handle")!;
        return (Task<TResponse>)metodo.Invoke(handler, new object?[] { command, cancellationToken })!;
    }

    public Task<TResponse> Send<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default)
    {
        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResponse));
        var handler = _sp.GetRequiredService(handlerType);
        var metodo = handlerType.GetMethod("Handle")!;
        return (Task<TResponse>)metodo.Invoke(handler, new object?[] { query, cancellationToken })!;
    }

    // Mantido para compatibilidade com a abstração IMediator (comandos sem retorno usam Unit).
    public Task Send<TCommand>(TCommand command, CancellationToken cancellationToken = default) where TCommand : ICommand<Unit>
    {
        return Send<Unit>(command, cancellationToken);
    }
}
