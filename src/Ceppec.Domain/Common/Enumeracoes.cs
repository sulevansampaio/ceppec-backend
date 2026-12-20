namespace Ceppec.Domain.Common;

public enum PapelUsuario
{
    Cliente = 1,
    Admin = 2
}

public enum StatusPedido
{
    Carrinho = 1,
    AguardandoPagamento = 2,
    Pago = 3,
    Preparando = 4,
    Enviado = 5,
    Entregue = 6,
    Cancelado = 7
}

public enum TipoEntrega
{
    Envio = 1,
    Retirada = 2
}

public enum MetodoPagamento
{
    Pix = 1,
    CartaoCredito = 2,
    Boleto = 3
}

public enum StatusPagamento
{
    Pendente = 1,
    Aprovado = 2,
    Recusado = 3,
    Estorno = 4
}

public enum TipoParceiro
{
    Apoiador = 1,
    Parceiro = 2
}

public enum TipoConteudo
{
    Noticia = 1,
    Receita = 2
}

public enum TipoTamanhoImagem
{
    Thumb = 1,
    Card = 2,
    Full = 3
}

public enum CategoriaProduto
{
    Farinhas = 1,
    Frutos = 2,
    Oleos = 3,
    Chas = 4,
    Doces = 5,
    Especiarias = 6,
    Outros = 7
}

public sealed record Cpf(string Valor)
{
    public bool Valido => Validar(Valor);

    private static bool Validar(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf)) return false;
        var digitos = cpf.Where(char.IsDigit).ToArray();
        if (digitos.Length != 11) return false;
        if (digitos.Distinct().Count() == 1) return false;

        int soma = 0;
        for (int i = 0; i < 9; i++) soma += (digitos[i] - '0') * (10 - i);
        int resto = soma % 11;
        int digito1 = resto < 2 ? 0 : 11 - resto;
        if ((digitos[9] - '0') != digito1) return false;

        soma = 0;
        for (int i = 0; i < 10; i++) soma += (digitos[i] - '0') * (11 - i);
        resto = soma % 11;
        int digito2 = resto < 2 ? 0 : 11 - resto;
        return (digitos[10] - '0') == digito2;
    }

    public static Cpf? TryParse(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return null;
        var cpf = new Cpf(valor!);
        return cpf.Valido ? cpf : null;
    }
}

public sealed record EmailEndereco(string Valor)
{
    public bool Valido =>
        !string.IsNullOrWhiteSpace(Valor) &&
        Valor.Contains('@') &&
        Valor.Split('@').Length == 2 &&
        Valor.Split('@')[1].Contains('.');

    public static EmailEndereco? TryParse(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return null;
        var email = new EmailEndereco(valor!);
        return email.Valido ? email : null;
    }
}

public sealed record Slug(string Valor)
{
    public static Slug Gerar(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) throw new ArgumentException("Texto não pode ser vazio", nameof(texto));
        var slug = texto.Trim().ToLowerInvariant();
        foreach (var c in new[] { ' ', 'á', 'à', 'ã', 'â', 'ä', 'é', 'ê', 'í', 'î', 'ó', 'ô', 'õ', 'ö', 'ú', 'ü', 'ç' })
        {
            slug = slug.Replace(c, '-');
        }
        var mapaAcentos = new Dictionary<char, char>
        {
            {'á','a'},{'à','a'},{'ã','a'},{'â','a'},{'ä','a'},
            {'é','e'},{'ê','e'},{'í','i'},{'î','i'},
            {'ó','o'},{'ô','o'},{'õ','o'},{'ö','o'},
            {'ú','u'},{'ü','u'},{'ç','c'}
        };
        var resultado = new System.Text.StringBuilder();
        foreach (var c in slug)
        {
            if (mapaAcentos.TryGetValue(c, out var semAcento))
                resultado.Append(semAcento);
            else if (char.IsLetterOrDigit(c) || c == '-')
                resultado.Append(c);
        }
        var final = resultado.ToString();
        while (final.Contains("--")) final = final.Replace("--", "-");
        final = final.Trim('-');
        return new Slug(final);
    }
}
