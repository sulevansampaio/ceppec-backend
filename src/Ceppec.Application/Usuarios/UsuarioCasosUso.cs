using Ceppec.Application.Abstractions.Authentication;
using Ceppec.Application.Abstractions.Data;
using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Domain.Common;
using Ceppec.Domain.Users;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Ceppec.Application.Usuarios;

public sealed record RegistrarUsuarioCommand(
    string Email,
    string Senha,
    string Nome,
    string? Sobrenome,
    string? Cpf,
    DateTime? DataNascimento,
    string? WhatsApp) : ICommand<LoginResultado>;

public sealed class RegistrarUsuarioValidator : AbstractValidator<RegistrarUsuarioCommand>
{
    public RegistrarUsuarioValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Senha).NotEmpty().MinimumLength(6);
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(100);
    }
}

public sealed class RegistrarUsuarioHandler : ICommandHandler<RegistrarUsuarioCommand, LoginResultado>
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _senha;
    private readonly ITokenProvider _token;
    public RegistrarUsuarioHandler(IApplicationDbContext db, IPasswordHasher senha, ITokenProvider token)
    {
        _db = db; _senha = senha; _token = token;
    }

    public async Task<SharedKernel.Result<LoginResultado>> Handle(RegistrarUsuarioCommand command, CancellationToken ct)
    {
        if (await _db.Usuarios.AnyAsync(u => u.Email.Valor == command.Email, ct))
            return SharedKernel.Result.Failure<LoginResultado>(SharedKernel.Error.Conflict("Usuario.EmailDuplicado", "E-mail já cadastrado"));

        var usuario = Usuario.Cadastrar(command.Email, _senha.Hash(command.Senha), command.Nome, command.Sobrenome, PapelUsuario.Cliente);
        if (command.Cpf is not null) usuario.AtualizarPerfil(command.Nome, command.Sobrenome, command.Cpf, command.DataNascimento, command.WhatsApp);

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync(ct);

        var accessToken = _token.Create(usuario);
        var refresh = _token.GenerateRefreshToken();
        _db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuario.Id,
            Token = refresh,
            ExpiraEm = DateTime.UtcNow.AddDays(7),
            CriadoEm = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);

        return SharedKernel.Result.Success(new LoginResultado(accessToken, refresh, usuario.Id, usuario.Nome, usuario.Papel.ToString()));
    }
}

public sealed record LoginCommand(string Email, string Senha) : ICommand<LoginResultado>;

public sealed record LoginResultado(string AccessToken, string RefreshToken, Guid UsuarioId, string Nome, string Papel);

public sealed class LoginHandler : ICommandHandler<LoginCommand, LoginResultado>
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _senha;
    private readonly ITokenProvider _token;
    public LoginHandler(IApplicationDbContext db, IPasswordHasher senha, ITokenProvider token)
    {
        _db = db; _senha = senha; _token = token;
    }

    public async Task<SharedKernel.Result<LoginResultado>> Handle(LoginCommand command, CancellationToken ct)
    {
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email.Valor == command.Email, ct);
        if (usuario is null || !usuario.Ativo)
            return SharedKernel.Result.Failure<LoginResultado>(SharedKernel.Error.NotFound("Usuario.NaoEncontrado", "Usuário ou senha inválidos"));

        if (!_senha.Verify(command.Senha, usuario.SenhaHash))
            return SharedKernel.Result.Failure<LoginResultado>(SharedKernel.Error.Problem("Usuario.SenhaInvalida", "Usuário ou senha inválidos"));

        var accessToken = _token.Create(usuario);
        var refresh = _token.GenerateRefreshToken();
        _db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuario.Id,
            Token = refresh,
            ExpiraEm = DateTime.UtcNow.AddDays(7),
            CriadoEm = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);

        return SharedKernel.Result.Success(new LoginResultado(accessToken, refresh, usuario.Id, usuario.Nome, usuario.Papel.ToString()));
    }
}

public sealed record RefreshCommand(string RefreshToken) : ICommand<LoginResultado>;

public sealed class RefreshHandler : ICommandHandler<RefreshCommand, LoginResultado>
{
    private readonly IApplicationDbContext _db;
    private readonly ITokenProvider _token;
    public RefreshHandler(IApplicationDbContext db, ITokenProvider token) { _db = db; _token = token; }

    public async Task<SharedKernel.Result<LoginResultado>> Handle(RefreshCommand command, CancellationToken ct)
    {
        var rt = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == command.RefreshToken, ct);
        if (rt is null || !rt.Ativo)
            return SharedKernel.Result.Failure<LoginResultado>(SharedKernel.Error.NotFound("Token.Invalido", "Refresh token inválido ou expirado"));

        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == rt.UsuarioId, ct);
        if (usuario is null || !usuario.Ativo)
            return SharedKernel.Result.Failure<LoginResultado>(SharedKernel.Error.NotFound("Usuario.NaoEncontrado", "Usuário não encontrado"));

        rt.Revogar();
        var novoRefresh = _token.GenerateRefreshToken();
        _db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuario.Id,
            Token = novoRefresh,
            ExpiraEm = DateTime.UtcNow.AddDays(7),
            CriadoEm = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);

        var accessToken = _token.Create(usuario);
        return SharedKernel.Result.Success(new LoginResultado(accessToken, novoRefresh, usuario.Id, usuario.Nome, usuario.Papel.ToString()));
    }
}

public sealed record ObterPerfilQuery(Guid UsuarioId) : IQuery<PerfilDto>;

public sealed record PerfilDto(
    Guid Id,
    string Email,
    string Nome,
    string? Sobrenome,
    string? Cpf,
    DateTime? DataNascimento,
    string? WhatsApp,
    string Papel,
    bool Ativo);

public sealed class ObterPerfilHandler : IQueryHandler<ObterPerfilQuery, PerfilDto>
{
    private readonly IApplicationDbContext _db;
    public ObterPerfilHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<PerfilDto>> Handle(ObterPerfilQuery query, CancellationToken ct)
    {
        var u = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == query.UsuarioId, ct);
        if (u is null) return SharedKernel.Result.Failure<PerfilDto>(SharedKernel.Error.NotFound("Usuario.NaoEncontrado", "Usuário não encontrado"));

        return SharedKernel.Result.Success(new PerfilDto(
            u.Id, u.Email.Valor, u.Nome, u.Sobrenome, u.Cpf, u.DataNascimento, u.WhatsApp, u.Papel.ToString(), u.Ativo));
    }
}

public sealed record AtualizarPerfilCommand(
    Guid UsuarioId,
    string Nome,
    string? Sobrenome,
    string? Cpf,
    DateTime? DataNascimento,
    string? WhatsApp) : ICommand<Unit>;

public sealed class AtualizarPerfilValidator : AbstractValidator<AtualizarPerfilCommand>
{
    public AtualizarPerfilValidator()
    {
        RuleFor(x => x.UsuarioId).NotEmpty();
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(100);
    }
}

public sealed class AtualizarPerfilHandler : ICommandHandler<AtualizarPerfilCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    public AtualizarPerfilHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedKernel.Result<Unit>> Handle(AtualizarPerfilCommand command, CancellationToken ct)
    {
        var u = await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == command.UsuarioId, ct);
        if (u is null) return SharedKernel.Result.Failure<Unit>(SharedKernel.Error.NotFound("Usuario.NaoEncontrado", "Usuário não encontrado"));

        u.AtualizarPerfil(command.Nome, command.Sobrenome, command.Cpf, command.DataNascimento, command.WhatsApp);
        await _db.SaveChangesAsync(ct);
        return SharedKernel.Result.Success(new Unit());
    }
}
