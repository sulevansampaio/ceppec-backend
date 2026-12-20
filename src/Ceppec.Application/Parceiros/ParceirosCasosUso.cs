using Ceppec.Application.Abstractions.Data;
using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Domain.Common;
using Ceppec.Domain.Parceiros;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Ceppec.Application.Parceiros;

public sealed class ParceiroDto
{
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Tipo { get; init; } = string.Empty;
    public string? LogoCaminho { get; init; }
    public string? LogoUrl { get; init; }
    public string? Site { get; init; }
    public string? Descricao { get; init; }
    public bool Ativo { get; init; }
    public int OrdemExibicao { get; init; }
}

public sealed record ListarParceirosQuery(bool? Ativo = null) : IQuery<List<ParceiroDto>>;

public sealed class ListarParceirosHandler : IQueryHandler<ListarParceirosQuery, List<ParceiroDto>>
{
    private readonly IApplicationDbContext _db;
    public ListarParceirosHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<List<ParceiroDto>>> Handle(ListarParceirosQuery query, CancellationToken ct)
    {
        var q = _db.Parceiros.AsNoTracking();
        if (query.Ativo.HasValue) q = q.Where(p => p.Ativo == query.Ativo.Value);

        var parceiros = await q.OrderBy(p => p.OrdemExibicao).ThenBy(p => p.Nome)
            .Select(p => new ParceiroDto
            {
                Id = p.Id, Nome = p.Nome, Tipo = p.Tipo.ToString(), LogoCaminho = p.LogoCaminho,
                Site = p.Site, Descricao = p.Descricao, Ativo = p.Ativo, OrdemExibicao = p.OrdemExibicao
            })
            .ToListAsync(ct);
        return SharedKernel.Result.Success(parceiros);
    }
}

public sealed record CriarParceiroCommand(string Nome, int Tipo, string? LogoCaminho, string? Site, string? Descricao, int OrdemExibicao, bool Ativo) : ICommand<Guid>;

public sealed class CriarParceiroHandler : ICommandHandler<CriarParceiroCommand, Guid>
{
    private readonly IApplicationDbContext _db;
    public CriarParceiroHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Guid>> Handle(CriarParceiroCommand command, CancellationToken ct)
    {
        if (!Enum.IsDefined(typeof(TipoParceiro), command.Tipo))
            return SharedKernel.Result.Failure<Guid>(SharedKernel.Error.Problem("Parceiro.TipoInvalido", "Tipo de parceiro inválido"));

        var parceiro = Parceiro.Criar(
            command.Nome, (TipoParceiro)command.Tipo, command.LogoCaminho, command.Site, command.Descricao, command.OrdemExibicao, command.Ativo);
        _db.Parceiros.Add(parceiro);
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(parceiro.Id);
    }
}
