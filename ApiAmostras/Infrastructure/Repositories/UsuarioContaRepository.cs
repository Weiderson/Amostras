using Amostras.Shared;
using ApiAmostras.Application.DTOs;
using ApiAmostras.Domain.Interfaces;
using ApiAmostras.Domain.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static ApiAmostras.Services.ServicoResposta;

namespace ApiAmostras.Infrastructure.Repositories;

internal sealed class UsuarioContaRepository(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IEmailSender<ApplicationUser> emailSender,
    JwtSettings jwt) : IUsuarioContaRepository
{
    public async Task<(RespostaGeral Resposta, string? LinkDesenvolvimento)> CreateAccount(
        Usuario usuario, Func<string, string, string> gerarLink)
    {
        var user = await userManager.FindByEmailAsync(usuario.Email);
        if (user is null)
        {
            user = new ApplicationUser { UserName = usuario.Email, Email = usuario.Email };
            var criado = await userManager.CreateAsync(user, usuario.Password);
            if (!criado.Succeeded)
            {
                var erro = criado.Errors.Any(e => e.Code is nameof(IdentityErrorDescriber.DuplicateEmail)
                    or nameof(IdentityErrorDescriber.DuplicateUserName))
                    ? ErroOperacao.Conflito
                    : ErroOperacao.Invalido;
                return (new(false, string.Join(" ", criado.Errors.Select(e => e.Description).Distinct()), erro), null);
            }
        }
        else
        {
            return (new(false, ErrosDeConta.EmailJaCadastrado, ErroOperacao.Conflito), null);
        }

        return await EnviarConfirmacaoAsync(user, usuario.Email, gerarLink);
    }

    public async Task<(RespostaGeral Resposta, string? LinkDesenvolvimento)> ReenviarConfirmacaoAsync(
        LoginDTO dados, Func<string, string, string> gerarLink)
    {
        var user = await userManager.FindByEmailAsync(dados.Email);
        if (user is null || await userManager.IsEmailConfirmedAsync(user) ||
            !await PodeReenviarAsync(user, dados.Password))
        {
            return (new(false, "Cadastro pendente não encontrado ou credenciais inválidas.", ErroOperacao.Invalido), null);
        }

        return await EnviarConfirmacaoAsync(user, dados.Email, gerarLink);
    }

    private async Task<(RespostaGeral Resposta, string? LinkDesenvolvimento)> EnviarConfirmacaoAsync(
        ApplicationUser user, string email, Func<string, string, string> gerarLink)
    {
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var link = gerarLink(user.Id, WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token)));
        await emailSender.SendConfirmationLinkAsync(user, email, link);
        var desenvolvimento = emailSender is DevelopmentEmailSender<ApplicationUser> ? link : null;
        return (new(true, "Confirme seu e-mail para entrar."), desenvolvimento);
    }

    private async Task<bool> PodeReenviarAsync(ApplicationUser user, string password)
    {
        if (await userManager.IsLockedOutAsync(user))
        {
            return false;
        }

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            await userManager.AccessFailedAsync(user);
            return false;
        }

        return (await userManager.ResetAccessFailedCountAsync(user)).Succeeded;
    }

    public async Task<bool> ConfirmarEmailAsync(string userId, string code)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return false;
        }

        return CodigoDeConta.TentarDecodificar(code, out var token) &&
            (await userManager.ConfirmEmailAsync(user, token)).Succeeded;
    }

    public async Task<RespostaLogin> LoginAccount(LoginDTO dados)
    {
        var user = await userManager.FindByEmailAsync(dados.Email);
        if (user is null || !(await signInManager.CheckPasswordSignInAsync(user, dados.Password, lockoutOnFailure: true)).Succeeded)
        {
            return new(false, null, "Credenciais inválidas ou e-mail pendente de confirmação.");
        }

        if (user.TwoFactorEnabled)
        {
            if (string.IsNullOrWhiteSpace(dados.CodigoAutenticador))
            {
                return new(false, null, "Informe o código do aplicativo autenticador.") { RequerSegundoFator = true };
            }

            var codigo = dados.CodigoAutenticador.Replace(" ", "").Replace("-", "");
            if (!await userManager.VerifyTwoFactorTokenAsync(user, userManager.Options.Tokens.AuthenticatorTokenProvider, codigo))
            {
                await userManager.AccessFailedAsync(user);
                return new(false, null, "Código do autenticador inválido.") { RequerSegundoFator = true };
            }

            if (!(await userManager.ResetAccessFailedCountAsync(user)).Succeeded)
            {
                return new(false, null, "Não foi possível concluir a autenticação. Tente novamente.");
            }
        }

        var versao = SessaoJwt.Versao(user);
        if (versao is null)
        {
            return new(false, null, "Não foi possível iniciar uma sessão para esta conta.");
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(SessaoJwt.ClaimVersao, versao),
            new(ClaimTypes.Name, user.UserName ?? user.Id)
        };

        if (user.Email is not null)
        {
            claims.Add(new(ClaimTypes.Email, user.Email));
        }

        var token = new JwtSecurityToken(
            issuer: jwt.Issuer,
            audience: jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: new SigningCredentials(jwt.Key, SecurityAlgorithms.HmacSha256));

        return new(true, new JwtSecurityTokenHandler().WriteToken(token), "Entrada completa.");
    }
}
