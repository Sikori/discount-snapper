using System.ComponentModel.DataAnnotations;
using System.Net;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MimeKit;
using SchnappRabatt.Api.Features.Auth;

namespace SchnappRabatt.Api.Email;

public class SmtpOptions
{
    [Required] public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public string? User { get; set; }
    public string? Password { get; set; }
    [Required, EmailAddress] public string From { get; set; } = "";
}

public class WebOptions
{
    // Public address of the web app; email links point at its pages, not at this API.
    [Required, Url] public string BaseUrl { get; set; } = "";
}

// The one place mail leaves the app; tests swap it for a fake that records what was sent.
public interface IMailer
{
    Task Send(string to, string subject, string text, string button, string link);
}

// Turns Identity's emails into German mails whose links open the web app's pages.
public class IdentityEmails(IMailer mailer, IOptions<WebOptions> web) : IEmailSender<User>
{
    public Task SendConfirmationLinkAsync(User user, string email, string confirmationLink)
    {
        // Identity hands us an HTML-encoded link to its own /confirmEmail; keep its query, point it at our page.
        var query = new Uri(WebUtility.HtmlDecode(confirmationLink)).Query;
        return mailer.Send(email, "Bitte bestätige deine E-Mail-Adresse",
            "Willkommen bei SchnappRabatt! Bitte bestätige deine E-Mail-Adresse:",
            "E-Mail-Adresse bestätigen", $"{web.Value.BaseUrl}/bestaetigen{query}");
    }

    public Task SendPasswordResetCodeAsync(User user, string email, string resetCode) =>
        mailer.Send(email, "Passwort zurücksetzen",
            "Du hast angefordert, dein Passwort zurückzusetzen. Falls nicht, ignoriere diese E-Mail.",
            "Neues Passwort festlegen",
            $"{web.Value.BaseUrl}/passwort-zuruecksetzen?email={Uri.EscapeDataString(email)}&code={Uri.EscapeDataString(resetCode)}");

    // Not called by MapIdentityApi (it sends codes, not links); required by the interface.
    public Task SendPasswordResetLinkAsync(User user, string email, string resetLink) =>
        mailer.Send(email, "Passwort zurücksetzen", "Lege hier ein neues Passwort fest:", "Neues Passwort festlegen", WebUtility.HtmlDecode(resetLink));

}

public class SmtpMailer(IOptions<SmtpOptions> smtp) : IMailer
{
    public async Task Send(string to, string subject, string text, string button, string link)
    {
        var o = smtp.Value;
        var message = new MimeMessage { Subject = subject };
        message.From.Add(new MailboxAddress("SchnappRabatt", o.From));
        message.To.Add(MailboxAddress.Parse(to));
        var href = WebUtility.HtmlEncode(link);
        message.Body = new BodyBuilder
        {
            TextBody = $"{text}\n\n{link}\n",
            HtmlBody = $"<p>{WebUtility.HtmlEncode(text)}</p><p><a href=\"{href}\">{WebUtility.HtmlEncode(button)}</a></p>",
        }.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(o.Host, o.Port, SecureSocketOptions.Auto);
        if (!string.IsNullOrEmpty(o.User)) await client.AuthenticateAsync(o.User, o.Password ?? "");
        await client.SendAsync(new SendRequest(message));
        await client.DisconnectAsync(true);
    }
}
