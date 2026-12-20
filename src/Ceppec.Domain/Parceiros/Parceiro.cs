using Ceppec.Domain.Common;
using SharedKernel;

namespace Ceppec.Domain.Parceiros;

public sealed class Parceiro : Entity
{
    private Parceiro() { }

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public TipoParceiro Tipo { get; private set; }
    public string? LogoCaminho { get; private set; }
    public string? Site { get; private set; }
    public string? Descricao { get; private set; }
    public bool Ativo { get; private set; }
    public int OrdemExibicao { get; private set; }
    public DateTime CriadoEm { get; private set; }

    public static Parceiro Criar(
        string nome,
        TipoParceiro tipo,
        string? logoCaminho,
        string? site,
        string? descricao,
        int ordemExibicao,
        bool ativo)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório", nameof(nome));
        return new Parceiro
        {
            Id = Guid.NewGuid(),
            Nome = nome.Trim(),
            Tipo = tipo,
            LogoCaminho = logoCaminho?.Trim(),
            Site = site?.Trim(),
            Descricao = descricao?.Trim(),
            OrdemExibicao = ordemExibicao,
            Ativo = ativo,
            CriadoEm = DateTime.UtcNow
        };
    }

    public void Atualizar(
        string nome,
        TipoParceiro tipo,
        string? logoCaminho,
        string? site,
        string? descricao,
        int ordemExibicao,
        bool ativo)
    {
        Nome = !string.IsNullOrWhiteSpace(nome) ? nome.Trim() : throw new ArgumentException("Nome é obrigatório", nameof(nome));
        Tipo = tipo;
        LogoCaminho = logoCaminho?.Trim();
        Site = site?.Trim();
        Descricao = descricao?.Trim();
        OrdemExibicao = ordemExibicao;
        Ativo = ativo;
    }
}
