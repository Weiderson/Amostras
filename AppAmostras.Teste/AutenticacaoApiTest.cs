using Amostras.Shared;
using ApiAmostras.Application.DTOs;
using ApiAmostras.Infrastructure;
using ApiAmostras.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Moq;
using System.Security.Claims;
using System.Security.Cryptography;

public class AutenticacaoApiTest
{
    [Theory]
    [InlineData(null, false, true)]
    [InlineData("123456", false, true)]
    [InlineData("123 456", true, true)]
    [InlineData(null, true, false)]
    public async Task ContaProtegidaSoRecebeTokenAposVerificacaoDoCodigo(
        string? codigo, bool codigoValido, bool usaSegundoFator)
    {
        var user = NovaConta();
        user.TwoFactorEnabled = usaSegundoFator;
        var users = CriarUserManager();
        users.Setup(manager => manager.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        var options = Options.Create(new IdentityOptions());
        users.Setup(manager => manager.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider, "123456"))
            .ReturnsAsync(codigoValido);
        users.Setup(manager => manager.AccessFailedAsync(user)).ReturnsAsync(IdentityResult.Success);
        users.Setup(manager => manager.ResetAccessFailedCountAsync(user)).ReturnsAsync(IdentityResult.Success);

        var signIn = new Mock<SignInManager<ApplicationUser>>(
            users.Object, new HttpContextAccessor(), Mock.Of<IUserClaimsPrincipalFactory<ApplicationUser>>(),
            options, NullLogger<SignInManager<ApplicationUser>>.Instance,
            Mock.Of<IAuthenticationSchemeProvider>(), Mock.Of<IUserConfirmation<ApplicationUser>>());
        signIn.Setup(manager => manager.CheckPasswordSignInAsync(user, "senha-de-teste", true))
            .ReturnsAsync(SignInResult.Success);

        var jwt = new JwtSettings(new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32)), "teste", "teste");
        var repo = new UsuarioContaRepository(users.Object, signIn.Object, Mock.Of<IEmailSender<ApplicationUser>>(), jwt);
        var resposta = await repo.LoginAccount(new LoginDTO
        {
            Email = user.Email!,
            Password = "senha-de-teste",
            CodigoAutenticador = codigo
        });

        Assert.Equal(codigoValido, resposta.Flag);
        Assert.Equal(codigoValido, resposta.Token is not null);
        Assert.Equal(usaSegundoFator && !codigoValido, resposta.RequerSegundoFator);
        if (usaSegundoFator && codigo is not null && !codigoValido)
        {
            users.Verify(manager => manager.AccessFailedAsync(user), Times.Once);
        }
    }

    [Theory]
    [InlineData("atualizada")]
    [InlineData("excluida")]
    [InlineData("valida")]
    [InlineData("sem-versao")]
    [InlineData("segundo-fator-ativado")]
    public async Task SessaoDependeDoEstadoAtualDaConta(string estado)
    {
        var user = NovaConta();
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, user.Id) };
        if (estado != "sem-versao")
        {
            claims.Add(new(SessaoJwt.ClaimVersao, SessaoJwt.Versao(user)!));
        }

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "Teste"));
        if (estado == "atualizada")
        {
            user.SecurityStamp = Guid.NewGuid().ToString();
        }

        if (estado == "segundo-fator-ativado")
        {
            user.TwoFactorEnabled = true;
        }

        var users = CriarUserManager();
        users.Setup(manager => manager.GetUserAsync(principal)).ReturnsAsync(estado == "excluida" ? null : user);

        using var services = new ServiceCollection().AddSingleton(users.Object).BuildServiceProvider();
        var context = new TokenValidatedContext(new DefaultHttpContext { RequestServices = services },
            new AuthenticationScheme("Bearer", null, typeof(JwtBearerHandler)), new JwtBearerOptions())
        {
            Principal = principal
        };

        await SessaoJwt.ValidarAsync(context);

        Assert.Equal(estado != "valida", context.Result?.Failure is not null);
    }

    [Fact]
    public void CodigoDeContaPreservaUmTokenCodificado()
    {
        var codigo = Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlEncode("token-de-teste"u8.ToArray());

        Assert.True(CodigoDeConta.TentarDecodificar(codigo, out var token));
        Assert.Equal("token-de-teste", token);
    }

    private static ApplicationUser NovaConta() => new()
    {
        Id = "conta-teste",
        Email = "teste@example.invalid",
        EmailConfirmed = true,
        SecurityStamp = Guid.NewGuid().ToString()
    };

    private static Mock<UserManager<ApplicationUser>> CriarUserManager() => new(
        Mock.Of<IUserStore<ApplicationUser>>(),
        Options.Create(new IdentityOptions()),
        Mock.Of<IPasswordHasher<ApplicationUser>>(),
        Array.Empty<IUserValidator<ApplicationUser>>(),
        Array.Empty<IPasswordValidator<ApplicationUser>>(),
        Mock.Of<ILookupNormalizer>(),
        new IdentityErrorDescriber(),
        new ServiceCollection().BuildServiceProvider(),
        NullLogger<UserManager<ApplicationUser>>.Instance);
}
