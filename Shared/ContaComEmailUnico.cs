using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Amostras.Shared;

internal sealed class ErrosDeConta : IdentityErrorDescriber
{
    internal const string EmailJaCadastrado = "Este e-mail já está cadastrado.";

    public override IdentityError DefaultError() =>
        Criar(nameof(DefaultError), "Não foi possível concluir a operação.");
    public override IdentityError ConcurrencyFailure() =>
        Criar(nameof(ConcurrencyFailure), "A conta foi alterada em outra operação. Tente novamente.");
    public override IdentityError PasswordMismatch() =>
        Criar(nameof(PasswordMismatch), "Senha incorreta.");
    public override IdentityError InvalidToken() =>
        Criar(nameof(InvalidToken), "O link ou código é inválido ou expirou.");
    public override IdentityError RecoveryCodeRedemptionFailed() =>
        Criar(nameof(RecoveryCodeRedemptionFailed), "O código de recuperação é inválido ou já foi usado.");
    public override IdentityError LoginAlreadyAssociated() =>
        Criar(nameof(LoginAlreadyAssociated), "Esta conta externa já está vinculada a um cadastro.");
    public override IdentityError InvalidUserName(string? userName) =>
        Criar(nameof(InvalidUserName), "O nome de usuário é inválido.");
    public override IdentityError InvalidEmail(string? email) =>
        Criar(nameof(InvalidEmail), "Informe um e-mail válido.");
    public override IdentityError DuplicateEmail(string email) =>
        Criar(nameof(DuplicateEmail), EmailJaCadastrado);
    public override IdentityError DuplicateUserName(string userName) =>
        Criar(nameof(DuplicateUserName), EmailJaCadastrado);
    public override IdentityError InvalidRoleName(string? role) =>
        Criar(nameof(InvalidRoleName), "O nome do perfil de acesso é inválido.");
    public override IdentityError DuplicateRoleName(string role) =>
        Criar(nameof(DuplicateRoleName), "Já existe um perfil de acesso com este nome.");
    public override IdentityError UserAlreadyHasPassword() =>
        Criar(nameof(UserAlreadyHasPassword), "Esta conta já tem uma senha.");
    public override IdentityError UserLockoutNotEnabled() =>
        Criar(nameof(UserLockoutNotEnabled), "O bloqueio desta conta está desativado.");
    public override IdentityError UserAlreadyInRole(string role) =>
        Criar(nameof(UserAlreadyInRole), "O usuário já tem este perfil de acesso.");
    public override IdentityError UserNotInRole(string role) =>
        Criar(nameof(UserNotInRole), "O usuário não tem este perfil de acesso.");
    public override IdentityError PasswordTooShort(int length) =>
        Criar(nameof(PasswordTooShort), $"Use pelo menos {length} caracteres na senha.");
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
        Criar(nameof(PasswordRequiresUniqueChars), $"Use pelo menos {uniqueChars} caracteres diferentes na senha.");
    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Criar(nameof(PasswordRequiresNonAlphanumeric), "Inclua um caractere especial na senha.");
    public override IdentityError PasswordRequiresDigit() =>
        Criar(nameof(PasswordRequiresDigit), "Inclua um número na senha.");
    public override IdentityError PasswordRequiresLower() =>
        Criar(nameof(PasswordRequiresLower), "Inclua uma letra minúscula na senha.");
    public override IdentityError PasswordRequiresUpper() =>
        Criar(nameof(PasswordRequiresUpper), "Inclua uma letra maiúscula na senha.");

    private static IdentityError Criar(string codigo, string mensagem) =>
        new() { Code = codigo, Description = mensagem };
}

internal sealed class ContaComEmailUnico<TUser, TContext>(TContext context, IdentityErrorDescriber errors)
    : UserStore<TUser, IdentityRole, TContext>(context, errors)
    where TUser : IdentityUser
    where TContext : DbContext
{
    public override Task<IdentityResult> CreateAsync(TUser user, CancellationToken cancellationToken = default) =>
        SalvarAsync(user, () => base.CreateAsync(user, cancellationToken));

    public override Task<IdentityResult> UpdateAsync(TUser user, CancellationToken cancellationToken = default) =>
        SalvarAsync(user, () => base.UpdateAsync(user, cancellationToken));

    private async Task<IdentityResult> SalvarAsync(TUser user, Func<Task<IdentityResult>> salvar)
    {
        try
        {
            return await salvar();
        }
        catch (DbUpdateException ex) when (SqlServerErrors.IsAccountEmailDuplicate(ex))
        {
            Context.Entry(user).State = EntityState.Detached;
            return IdentityResult.Failed(ErrorDescriber.DuplicateEmail(user.Email ?? string.Empty));
        }
    }
}
