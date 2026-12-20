using Ceppec.Application.Abstractions.Data;
using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Domain.Common;
using Ceppec.Domain.Conteudo;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Ceppec.Application.Conteudo;

public sealed record ListarNoticiasQuery() : IQuery<List<ConteudoDto>>;

public sealed class ListarNoticiasHandler : IQueryHandler<ListarNoticiasQuery, List<ConteudoDto>>
{
    private readonly IApplicationDbContext _db;
    public ListarNoticiasHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<List<ConteudoDto>>> Handle(ListarNoticiasQuery query, CancellationToken ct)
    {
        var noticias = await _db.Noticias
            .AsNoTracking()
            .Where(n => n.Ativo)
            .OrderByDescending(n => n.CriadoEm)
            .Select(n => new ConteudoDto
            {
                Id = n.Id, Titulo = n.Titulo, Slug = n.Slug.Valor, Resumo = n.Resumo,
                ConteudoHtml = n.ConteudoHtml, FotoCaminho = n.FotoCaminho, Ativo = n.Ativo,
                CriadoEm = n.CriadoEm, PublicadoEm = n.PublicadoEm, Tipo = "Noticia"
            })
            .ToListAsync(ct);
        return SharedKernel.Result.Success(noticias);
    }
}

public sealed record ObterNoticiaQuery(string Slug) : IQuery<ConteudoDto?>;

public sealed class ObterNoticiaHandler : IQueryHandler<ObterNoticiaQuery, ConteudoDto?>
{
    private readonly IApplicationDbContext _db;
    public ObterNoticiaHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<ConteudoDto?>> Handle(ObterNoticiaQuery query, CancellationToken ct)
    {
        var n = await _db.Noticias.AsNoTracking().FirstOrDefaultAsync(x => x.Slug.Valor == query.Slug && x.Ativo, ct);
        if (n is null) return SharedKernel.Result.Failure<ConteudoDto?>(SharedKernel.Error.NotFound("Noticia.NaoEncontrada", "Notícia não encontrada"));

        return SharedKernel.Result.Success<ConteudoDto?>(new ConteudoDto
        {
            Id = n.Id, Titulo = n.Titulo, Slug = n.Slug.Valor, Resumo = n.Resumo,
            ConteudoHtml = n.ConteudoHtml, FotoCaminho = n.FotoCaminho, Ativo = n.Ativo,
            CriadoEm = n.CriadoEm, PublicadoEm = n.PublicadoEm, Tipo = "Noticia"
        });
    }
}

public sealed record CriarNoticiaCommand(string Titulo, string? Resumo, string? ConteudoHtml, string? FotoCaminho, bool Ativo) : ICommand<Guid>;

public sealed class CriarNoticiaHandler : ICommandHandler<CriarNoticiaCommand, Guid>
{
    private readonly IApplicationDbContext _db;
    public CriarNoticiaHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Guid>> Handle(CriarNoticiaCommand command, CancellationToken ct)
    {
        var noticia = Noticia.Criar(command.Titulo, command.Resumo, command.ConteudoHtml, command.FotoCaminho, command.Ativo);
        _db.Noticias.Add(noticia);
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(noticia.Id);
    }
}

public sealed record AtualizarNoticiaCommand(Guid Id, string Titulo, string? Resumo, string? ConteudoHtml, string? FotoCaminho, bool Ativo) : ICommand<Unit>;

public sealed class AtualizarNoticiaHandler : ICommandHandler<AtualizarNoticiaCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    public AtualizarNoticiaHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Unit>> Handle(AtualizarNoticiaCommand command, CancellationToken ct)
    {
        var n = await _db.Noticias.FirstOrDefaultAsync(x => x.Id == command.Id, ct);
        if (n is null) return SharedKernel.Result.Failure<Unit>(SharedKernel.Error.NotFound("Noticia.NaoEncontrada", "Notícia não encontrada"));
        n.Atualizar(command.Titulo, command.Resumo, command.ConteudoHtml, command.FotoCaminho, command.Ativo);
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(new Unit());
    }
}

public sealed record ListarReceitasQuery() : IQuery<List<ReceitaDto>>;

public sealed class ListarReceitasHandler : IQueryHandler<ListarReceitasQuery, List<ReceitaDto>>
{
    private readonly IApplicationDbContext _db;
    public ListarReceitasHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<List<ReceitaDto>>> Handle(ListarReceitasQuery query, CancellationToken ct)
    {
        var receitas = await _db.Receitas
            .AsNoTracking()
            .Where(r => r.Ativo)
            .OrderByDescending(r => r.CriadoEm)
            .Select(r => new ReceitaDto
            {
                Id = r.Id, Titulo = r.Titulo, Slug = r.Slug.Valor, Resumo = r.Resumo,
                ConteudoHtml = r.ConteudoHtml, FotoCaminho = r.FotoCaminho, Ativo = r.Ativo,
                CriadoEm = r.CriadoEm, PublicadoEm = r.PublicadoEm, Tipo = "Receita",
                Ingredientes = r.Ingredientes, Passos = r.Passos,
                TempoPreparoMinutos = r.TempoPreparoMinutos, Porcoes = r.Porcoes,
                ProdutoRelacionadoId = r.ProdutoRelacionadoId
            })
            .ToListAsync(ct);
        return SharedKernel.Result.Success(receitas);
    }
}

public sealed record ObterReceitaQuery(string Slug) : IQuery<ReceitaDto?>;

public sealed class ObterReceitaHandler : IQueryHandler<ObterReceitaQuery, ReceitaDto?>
{
    private readonly IApplicationDbContext _db;
    public ObterReceitaHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<ReceitaDto?>> Handle(ObterReceitaQuery query, CancellationToken ct)
    {
        var r = await _db.Receitas.AsNoTracking().FirstOrDefaultAsync(x => x.Slug.Valor == query.Slug && x.Ativo, ct);
        if (r is null) return SharedKernel.Result.Failure<ReceitaDto?>(SharedKernel.Error.NotFound("Receita.NaoEncontrada", "Receita não encontrada"));

        return SharedKernel.Result.Success<ReceitaDto?>(new ReceitaDto
        {
            Id = r.Id, Titulo = r.Titulo, Slug = r.Slug.Valor, Resumo = r.Resumo,
            ConteudoHtml = r.ConteudoHtml, FotoCaminho = r.FotoCaminho, Ativo = r.Ativo,
            CriadoEm = r.CriadoEm, PublicadoEm = r.PublicadoEm, Tipo = "Receita",
            Ingredientes = r.Ingredientes, Passos = r.Passos,
            TempoPreparoMinutos = r.TempoPreparoMinutos, Porcoes = r.Porcoes,
            ProdutoRelacionadoId = r.ProdutoRelacionadoId
        });
    }
}

public sealed record CriarReceitaCommand(
    string Titulo,
    string[] Ingredientes,
    string[] Passos,
    int TempoPreparoMinutos,
    int Porcoes,
    string? Resumo,
    string? ConteudoHtml,
    string? FotoCaminho,
    Guid? ProdutoRelacionadoId,
    bool Ativo) : ICommand<Guid>;

public sealed class CriarReceitaHandler : ICommandHandler<CriarReceitaCommand, Guid>
{
    private readonly IApplicationDbContext _db;
    public CriarReceitaHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Guid>> Handle(CriarReceitaCommand command, CancellationToken ct)
    {
        var receita = Receita.Criar(
            command.Titulo, command.Ingredientes, command.Passos,
            command.TempoPreparoMinutos, command.Porcoes, command.Resumo,
            command.ConteudoHtml, command.FotoCaminho, command.ProdutoRelacionadoId, command.Ativo);
        _db.Receitas.Add(receita);
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(receita.Id);
    }
}

public sealed record AdicionarAvaliacaoCommand(Guid ConteudoId, int TipoConteudo, Guid UsuarioId, int Nota, string? Comentario) : ICommand<Unit>;

public sealed class AdicionarAvaliacaoHandler : ICommandHandler<AdicionarAvaliacaoCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    public AdicionarAvaliacaoHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Unit>> Handle(AdicionarAvaliacaoCommand command, CancellationToken ct)
    {
        if (command.Nota < 1 || command.Nota > 5)
            return SharedKernel.Result.Failure<Unit>(SharedKernel.Error.Problem("Avaliacao.NotaInvalida", "Nota deve ser entre 1 e 5"));

        var tipo = Enum.TryParse<TipoConteudo>(command.TipoConteudo.ToString(), out var t) ? t : TipoConteudo.Noticia;
        _db.AvaliacoesConteudo.Add(new AvaliacaoConteudo
        {
            Id = Guid.NewGuid(),
            ConteudoId = command.ConteudoId,
            TipoConteudo = tipo,
            UsuarioId = command.UsuarioId,
            Nota = command.Nota,
            Comentario = command.Comentario,
            CriadoEm = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(new Unit());
    }
}
