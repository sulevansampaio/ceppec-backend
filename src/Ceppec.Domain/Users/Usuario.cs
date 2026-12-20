using Ceppec.Domain.Common;
using SharedKernel;

namespace Ceppec.Domain.Users;

public sealed class Usuario : Entity
{
    private Usuario() { }

    public Guid Id { get; private set; }
    public EmailEndereco Email { get; private set; } = null!;
    public string Nome { get; private set; } = string.Empty;
    public string? Sobrenome { get; private set; }
    public string SenhaHash { get; private set; } = string.Empty;
    public PapelUsuario Papel { get; private set; } = PapelUsuario.Cliente;
    public string? Cpf { get; private set; }
    public DateTime? DataNascimento { get; private set; }
    public string? WhatsApp { get; private set; }
    public bool EmailConfirmado { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? AtualizadoEm { get; private set; }

    public static Usuario Cadastrar(
        string email,
        string senhaHash,
        string nome,
        string? sobrenome = null,
        PapelUsuario papel = PapelUsuario.Cliente)
    {
        var emailObj = EmailEndereco.TryParse(email)
            ?? throw new ArgumentException("E-mail inválido", nameof(email));
        if (string.IsNullOrWhiteSpace(senhaHash)) throw new ArgumentException("Senha é obrigatória", nameof(senhaHash));
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório", nameof(nome));

        return new Usuario
        {
            Id = Guid.NewGuid(),
            Email = emailObj,
            Nome = nome.Trim(),
            Sobrenome = sobrenome?.Trim(),
            SenhaHash = senhaHash,
            Papel = papel,
            Ativo = true,
            CriadoEm = DateTime.UtcNow
        };
    }

    public void AtualizarPerfil(
        string nome,
        string? sobrenome,
        string? cpf,
        DateTime? dataNascimento,
        string? whatsapp)
    {
        Nome = !string.IsNullOrWhiteSpace(nome) ? nome.Trim() : throw new ArgumentException("Nome é obrigatório", nameof(nome));
        Sobrenome = sobrenome?.Trim();
        Cpf = string.IsNullOrWhiteSpace(cpf) ? null : (Ceppec.Domain.Common.Cpf.TryParse(cpf)?.Valor ?? throw new ArgumentException("CPF inválido", nameof(cpf)));
        DataNascimento = dataNascimento;
        WhatsApp = whatsapp?.Trim();
        AtualizadoEm = DateTime.UtcNow;
    }

    public void AlterarSenha(string senhaHash)
    {
        if (string.IsNullOrWhiteSpace(senhaHash)) throw new ArgumentException("Senha é obrigatória", nameof(senhaHash));
        SenhaHash = senhaHash;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void ConfirmarEmail()
    {
        EmailConfirmado = true;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void DefinirPapel(PapelUsuario papel)
    {
        Papel = papel;
        AtualizadoEm = DateTime.UtcNow;
    }

    public void Desativar()
    {
        Ativo = false;
        AtualizadoEm = DateTime.UtcNow;
    }
}

public sealed class EnderecoUsuario : Entity
{
    private EnderecoUsuario() { }

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string Cep { get; private set; } = string.Empty;
    public string Logradouro { get; private set; } = string.Empty;
    public string? Numero { get; private set; }
    public string? Complemento { get; private set; }
    public string Bairro { get; private set; } = string.Empty;
    public string Cidade { get; private set; } = string.Empty;
    public string Uf { get; private set; } = string.Empty;
    public bool Principal { get; private set; }

    public static EnderecoUsuario Criar(
        Guid usuarioId,
        string cep,
        string logradouro,
        string? numero,
        string? complemento,
        string bairro,
        string cidade,
        string uf,
        bool principal)
    {
        if (usuarioId == Guid.Empty) throw new ArgumentException("Usuário inválido", nameof(usuarioId));
        if (string.IsNullOrWhiteSpace(cep)) throw new ArgumentException("CEP é obrigatório", nameof(cep));
        if (string.IsNullOrWhiteSpace(logradouro)) throw new ArgumentException("Logradouro é obrigatório", nameof(logradouro));

        return new EnderecoUsuario
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Cep = cep.Trim(),
            Logradouro = logradouro.Trim(),
            Numero = numero?.Trim(),
            Complemento = complemento?.Trim(),
            Bairro = bairro.Trim(),
            Cidade = cidade.Trim(),
            Uf = uf.Trim().ToUpperInvariant(),
            Principal = principal
        };
    }

    public void Atualizar(string cep, string logradouro, string? numero, string? complemento, string bairro, string cidade, string uf, bool principal)
    {
        Cep = !string.IsNullOrWhiteSpace(cep) ? cep.Trim() : throw new ArgumentException("CEP é obrigatório", nameof(cep));
        Logradouro = !string.IsNullOrWhiteSpace(logradouro) ? logradouro.Trim() : throw new ArgumentException("Logradouro é obrigatório", nameof(logradouro));
        Numero = numero?.Trim();
        Complemento = complemento?.Trim();
        Bairro = !string.IsNullOrWhiteSpace(bairro) ? bairro.Trim() : throw new ArgumentException("Bairro é obrigatório", nameof(bairro));
        Cidade = !string.IsNullOrWhiteSpace(cidade) ? cidade.Trim() : throw new ArgumentException("Cidade é obrigatória", nameof(cidade));
        Uf = !string.IsNullOrWhiteSpace(uf) ? uf.Trim().ToUpperInvariant() : throw new ArgumentException("UF é obrigatória", nameof(uf));
        Principal = principal;
    }
}

public sealed class RefreshToken : Entity
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEm { get; set; }
    public DateTime? RevogadoEm { get; set; }
    public string? SubstituidoPorToken { get; set; }
    public DateTime CriadoEm { get; set; }

    public bool Ativo => !RevogadoEm.HasValue && ExpiraEm > DateTime.UtcNow;

    public void Revogar()
    {
        RevogadoEm = DateTime.UtcNow;
    }
}
