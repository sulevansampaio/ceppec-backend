using Ceppec.Domain.Common;
using SharedKernel;

namespace Ceppec.Domain.Conteudo;

public abstract class ConteudoBase : Entity
{
    protected ConteudoBase() { }

    public Guid Id { get; protected set; }
    public string Titulo { get; protected set; } = string.Empty;
    public Slug Slug { get; protected set; } = null!;
    public string? Resumo { get; protected set; }
    public string? ConteudoHtml { get; protected set; }
    public string? FotoCaminho { get; protected set; }
    public bool Ativo { get; protected set; }
    public DateTime CriadoEm { get; protected set; }
    public DateTime? AtualizadoEm { get; protected set; }
    public DateTime? PublicadoEm { get; protected set; }

    public static Slug GerarSlug(string titulo) => Slug.Gerar(titulo);

    protected ConteudoBase DefinirSlug(string titulo)
    {
        Slug = GerarSlug(titulo);
        return this;
    }

    public void Atualizar(string titulo, string? resumo, string? conteudoHtml, string? fotoCaminho, bool ativo)
    {
        Titulo = !string.IsNullOrWhiteSpace(titulo) ? titulo.Trim() : throw new ArgumentException("Título é obrigatório", nameof(titulo));
        DefinirSlug(titulo);
        Resumo = resumo?.Trim();
        ConteudoHtml = conteudoHtml?.Trim();
        FotoCaminho = fotoCaminho?.Trim();
        Ativo = ativo;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void Publicar()
    {
        Ativo = true;
        PublicadoEm = DateTime.UtcNow;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void Despublicar()
    {
        Ativo = false;
        AtualizadoEm = DateTime.UtcNow;
    }
}

public sealed class Noticia : ConteudoBase
{
    private Noticia() { }

    public static Noticia Criar(
        string titulo,
        string? resumo,
        string? conteudoHtml,
        string? fotoCaminho,
        bool ativo)
    {
        if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("Título é obrigatório", nameof(titulo));

        var noticia = new Noticia
        {
            Id = Guid.NewGuid(),
            CriadoEm = DateTime.UtcNow,
            Ativo = ativo
        };
        noticia.Atualizar(titulo, resumo, conteudoHtml, fotoCaminho, ativo);
        return noticia;
    }
}

public sealed class Receita : ConteudoBase
{
    private Receita() { }

    public string[] Ingredientes { get; private set; } = [];
    public string[] Passos { get; private set; } = [];
    public int TempoPreparoMinutos { get; private set; }
    public int Porcoes { get; private set; }
    public Guid? ProdutoRelacionadoId { get; private set; }

    public static Receita Criar(
        string titulo,
        string[] ingredientes,
        string[] passos,
        int tempoPreparoMinutos,
        int porcoes,
        string? resumo,
        string? conteudoHtml,
        string? fotoCaminho,
        Guid? produtoRelacionadoId,
        bool ativo)
    {
        if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("Título é obrigatório", nameof(titulo));
        if (ingredientes is null || ingredientes.Length == 0) throw new ArgumentException("Informe ao menos um ingrediente", nameof(ingredientes));
        if (passos is null || passos.Length == 0) throw new ArgumentException("Informe ao menos um passo", nameof(passos));
        if (tempoPreparoMinutos <= 0) throw new ArgumentException("Tempo de preparo deve ser positivo", nameof(tempoPreparoMinutos));
        if (porcoes <= 0) throw new ArgumentException("Porções deve ser positivo", nameof(porcoes));

        var receita = new Receita
        {
            Id = Guid.NewGuid(),
            Ingredientes = ingredientes.Select(i => i.Trim()).ToArray(),
            Passos = passos.Select(p => p.Trim()).ToArray(),
            TempoPreparoMinutos = tempoPreparoMinutos,
            Porcoes = porcoes,
            CriadoEm = DateTime.UtcNow,
            Ativo = ativo,
            ProdutoRelacionadoId = produtoRelacionadoId
        };
        receita.Atualizar(titulo, resumo, conteudoHtml, fotoCaminho, ativo);
        return receita;
    }

    public void AtualizarReceita(
        string[] ingredientes,
        string[] passos,
        int tempoPreparoMinutos,
        int porcoes,
        Guid? produtoRelacionadoId)
    {
        Ingredientes = ingredientes.Select(i => i.Trim()).ToArray();
        Passos = passos.Select(p => p.Trim()).ToArray();
        TempoPreparoMinutos = tempoPreparoMinutos;
        Porcoes = porcoes;
        ProdutoRelacionadoId = produtoRelacionadoId;
        AtualizadoEm = DateTime.UtcNow;
    }
}

public sealed class AvaliacaoConteudo : Entity
{
    public Guid Id { get; set; }
    public Guid ConteudoId { get; set; }
    public TipoConteudo TipoConteudo { get; set; }
    public Guid UsuarioId { get; set; }
    public int Nota { get; set; }
    public string? Comentario { get; set; }
    public DateTime CriadoEm { get; set; }
}
