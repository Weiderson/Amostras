using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Amostras.Shared;

internal static class EmailSenderRegistration
{
    internal static void AddAmostrasEmail<TUser>(
        this IServiceCollection services, IConfiguration config, IHostEnvironment environment)
        where TUser : class
    {
        if (environment.IsDevelopment() && string.IsNullOrWhiteSpace(config["Email:Host"]))
        {
            services.AddSingleton<IEmailSender<TUser>, DevelopmentEmailSender<TUser>>();
            return;
        }

        services.AddSingleton<IEmailSender<TUser>, SmtpEmailSender<TUser>>();
    }
}

internal sealed class DevelopmentEmailSender<TUser> : IEmailSender<TUser> where TUser : class
{
    public Task SendConfirmationLinkAsync(TUser user, string email, string confirmationLink) => Task.CompletedTask;
    public Task SendPasswordResetLinkAsync(TUser user, string email, string resetLink) => Task.CompletedTask;
    public Task SendPasswordResetCodeAsync(TUser user, string email, string resetCode) => Task.CompletedTask;
}

internal sealed class SmtpEmailSender<TUser>(IConfiguration configuration) : IEmailSender<TUser> where TUser : class
{
    public Task SendConfirmationLinkAsync(TUser user, string email, string confirmationLink) =>
        SendAsync(email, "Confirme seu e-mail no Amostras",
            $"Para confirmar seu cadastro, acesse {PublicLink(confirmationLink)}");

    public Task SendPasswordResetLinkAsync(TUser user, string email, string resetLink) =>
        SendAsync(email, "Redefinição de senha do Amostras",
            $"Para redefinir sua senha, acesse {PublicLink(resetLink)}");

    public Task SendPasswordResetCodeAsync(TUser user, string email, string resetCode) =>
        SendAsync(email, "Redefinição de senha do Amostras", $"Seu código é {resetCode}");

    private Uri PublicLink(string link)
    {
        if (!Uri.TryCreate(configuration["Email:PublicOrigin"], UriKind.Absolute, out var origin) ||
            origin.Scheme != Uri.UriSchemeHttps || origin.AbsolutePath != "/" ||
            origin.UserInfo.Length != 0 || origin.Query.Length != 0 || origin.Fragment.Length != 0)
        {
            throw new InvalidOperationException("Configure Email:PublicOrigin com a origem HTTPS pública.");
        }

        var generated = new Uri(WebUtility.HtmlDecode(link), UriKind.Absolute);
        return new UriBuilder(origin) { Path = generated.AbsolutePath, Query = generated.Query }.Uri;
    }

    private async Task SendAsync(string email, string subject, string body)
    {
        var host = configuration["Email:Host"];
        var from = configuration["Email:From"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
        {
            throw new InvalidOperationException("Configure Email:Host e Email:From para enviar mensagens.");
        }

        using var message = new MailMessage(from, email, subject, body);
        using var client = new SmtpClient(host, configuration.GetValue("Email:Port", 587))
        {
            EnableSsl = true
        };

        var userName = configuration["Email:UserName"];
        if (!string.IsNullOrWhiteSpace(userName))
        {
            client.Credentials = new NetworkCredential(userName, configuration["Email:Password"]);
        }

        await client.SendMailAsync(message);
    }
}
