using Ceppec.Domain.Common;
using SharedKernel;

namespace Ceppec.Domain.Products;

public sealed class Produto : Entity
{
    private readonly List<Gramatura> _gramaturas = [];
    private readonly List<ProdutoFoto> _fotos = [];

    private Produto() { }

    public Guid Id { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public string Nome { get; private set; } = string.Empty;
    public string? DescricaoCurta { get; private set; }
    public string? Descricao { get; private set; }
    public CategoriaProduto Categoria { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? AtualizadoEm { get; private set; }
    public DateTime? DeletadoEm { get; private set; }
    public string? InformacaoNutricionalPlaceholder { get; private set; }

    public IReadOnlyCollection<Gramatura> Gramaturas => _gramaturas.AsReadOnly();
    public IReadOnlyCollection<ProdutoFoto> Fotos => _fotos.AsReadOnly();
    public InformacaoNutricional? InformacaoNutricional { get; set; }

    public static Produto Criar(
        string sku,
        string nome,
        CategoriaProduto categoria,
        string? descricaoCurta = null,
        string? descricao = null,
        string? informacaoNutricionalPlaceholder = null)
    {
        if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("SKU é obrigatório", nameof(sku));
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório", nameof(nome));

        return new Produto
        {
            Id = Guid.NewGuid(),
            Sku = sku.Trim(),
            Nome = nome.Trim(),
            Categoria = categoria,
            DescricaoCurta = descricaoCurta?.Trim(),
            Descricao = descricao?.Trim(),
            Ativo = true,
            CriadoEm = DateTime.UtcNow,
            InformacaoNutricionalPlaceholder = informacaoNutricionalPlaceholder
        };
    }

    public void Atualizar(string nome, string? descricaoCurta, string? descricao, CategoriaProduto categoria, bool ativo)
    {
        Nome = !string.IsNullOrWhiteSpace(nome) ? nome.Trim() : throw new ArgumentException("Nome é obrigatório", nameof(nome));
        DescricaoCurta = descricaoCurta?.Trim();
        Descricao = descricao?.Trim();
        Categoria = categoria;
        Ativo = ativo;
        AtualizadoEm = DateTime.UtcNow;
    }

    public Gramatura AdicionarGramatura(string nome, int pesoGrama, decimal preco, bool ativo = true)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome da gramatura é obrigatório", nameof(nome));
        if (pesoGrama <= 0) throw new ArgumentException("Peso deve ser positivo", nameof(pesoGrama));
        if (preco < 0) throw new ArgumentException("Preço não pode ser negativo", nameof(preco));

        var gramatura = Gramatura.Criar(Id, nome, pesoGrama, preco, ativo);
        _gramaturas.Add(gramatura);
        return gramatura;
    }

    public void RemoverGramatura(Guid gramaturaId)
    {
        var gramatura = _gramaturas.FirstOrDefault(g => g.Id == gramaturaId)
            ?? throw new KeyNotFoundException("Gramatura não encontrada");
        _gramaturas.Remove(gramatura);
    }

    public ProdutoFoto AdicionarFoto(string caminho, string? legenda, int ordem, TipoTamanhoImagem tipo)
    {
        if (string.IsNullOrWhiteSpace(caminho)) throw new ArgumentException("Caminho da foto é obrigatório", nameof(caminho));
        var foto = new ProdutoFoto
        {
            Id = Guid.NewGuid(),
            ProdutoId = Id,
            Caminho = caminho,
            Legenda = legenda,
            Ordem = ordem,
            Tipo = tipo,
            CriadoEm = DateTime.UtcNow
        };
        _fotos.Add(foto);
        return foto;
    }

    public void SoftDelete()
    {
        DeletadoEm = DateTime.UtcNow;
        Ativo = false;
    }

    public void Restaurar()
    {
        DeletadoEm = null;
        Ativo = true;
    }
}

public sealed class Gramatura : Entity
{
    private Gramatura() { }

    public Guid Id { get; private set; }
    public Guid ProdutoId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public int PesoGrama { get; private set; }
    public decimal Preco { get; private set; }
    public bool Ativo { get; private set; }

    public static Gramatura Criar(Guid produtoId, string nome, int pesoGrama, decimal preco, bool ativo)
    {
        if (produtoId == Guid.Empty) throw new ArgumentException("Produto inválido", nameof(produtoId));
        return new Gramatura
        {
            Id = Guid.NewGuid(),
            ProdutoId = produtoId,
            Nome = nome.Trim(),
            PesoGrama = pesoGrama,
            Preco = preco,
            Ativo = ativo
        };
    }

    public void Atualizar(string nome, int pesoGrama, decimal preco, bool ativo)
    {
        Nome = !string.IsNullOrWhiteSpace(nome) ? nome.Trim() : throw new ArgumentException("Nome é obrigatório", nameof(nome));
        PesoGrama = pesoGrama > 0 ? pesoGrama : throw new ArgumentException("Peso deve ser positivo", nameof(pesoGrama));
        Preco = preco >= 0 ? preco : throw new ArgumentException("Preço não pode ser negativo", nameof(preco));
        Ativo = ativo;
    }
}

public sealed class ProdutoFoto : Entity
{
    public Guid Id { get; set; }
    public Guid ProdutoId { get; set; }
    public string Caminho { get; set; } = string.Empty;
    public string? Legenda { get; set; }
    public int Ordem { get; set; }
    public TipoTamanhoImagem Tipo { get; set; }
    public DateTime CriadoEm { get; set; }
}

public sealed class InformacaoNutricional : Entity
{
    public Guid Id { get; private set; }
    public Guid ProdutoId { get; private set; }
    public int PorcaoGrama { get; private set; }
    public decimal Calorias { get; private set; }
    public decimal CarboidratosG { get; private set; }
    public decimal ProteinasG { get; private set; }
    public decimal GordurasG { get; private set; }
    public decimal GordurasSaturadasG { get; private set; }
    public decimal FibraG { get; private set; }
    public decimal SodioMg { get; private set; }
    public decimal PercentualVDCalorias { get; private set; }
    public bool EhPlaceholder { get; private set; }
    public DateTime AtualizadoEm { get; private set; }

    private InformacaoNutricional() { }

    public static InformacaoNutricional CriarPlaceholder(Guid produtoId, int porcaoGrama)
    {
        return new InformacaoNutricional
        {
            Id = Guid.NewGuid(),
            ProdutoId = produtoId,
            PorcaoGrama = porcaoGrama,
            Calorias = 0,
            CarboidratosG = 0,
            ProteinasG = 0,
            GordurasG = 0,
            GordurasSaturadasG = 0,
            FibraG = 0,
            SodioMg = 0,
            PercentualVDCalorias = 0,
            EhPlaceholder = true,
            AtualizadoEm = DateTime.UtcNow
        };
    }

    public void AtualizarValores(
        decimal calorias,
        decimal carboidratosG,
        decimal proteinasG,
        decimal gordurasG,
        decimal gordurasSaturadasG,
        decimal fibraG,
        decimal sodioMg,
        decimal percentualVDCalorias,
        bool ehPlaceholder = false)
    {
        Calorias = calorias;
        CarboidratosG = carboidratosG;
        ProteinasG = proteinasG;
        GordurasG = gordurasG;
        GordurasSaturadasG = gordurasSaturadasG;
        FibraG = fibraG;
        SodioMg = sodioMg;
        PercentualVDCalorias = percentualVDCalorias;
        EhPlaceholder = ehPlaceholder;
        AtualizadoEm = DateTime.UtcNow;
    }
}
