using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace CCLogAPI.Services;

public interface IEmailService
{
    Task SendAsync(string toAddress, string subject, string htmlBody, string ccAddress = null);
}

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendAsync(string toAddress, string subject, string htmlBody, string ccAddress = null)
    {
        var hasOverrideRecipient = !string.IsNullOrWhiteSpace(_settings.OverrideToAddress);
        var effectiveToAddress = hasOverrideRecipient ? _settings.OverrideToAddress!.Trim() : toAddress;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromDisplayName, _settings.FromAddress));
        message.To.Add(MailboxAddress.Parse(effectiveToAddress));
        if (!hasOverrideRecipient && !string.IsNullOrWhiteSpace(ccAddress))
            message.Cc.Add(MailboxAddress.Parse(ccAddress));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlBody };

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_settings.FromAddress, _settings.FromPassword);
            await client.SendAsync(message);
            _logger.LogInformation(
                "Email sent to {ToAddress}{Cc}: {Subject}{OverrideInfo}",
                effectiveToAddress,
                !hasOverrideRecipient && ccAddress != null ? $" (cc: {ccAddress})" : string.Empty,
                subject,
                hasOverrideRecipient ? $" (override enabled, original to: {toAddress})" : string.Empty);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {ToAddress}: {Subject}", effectiveToAddress, subject);
            throw;
        }
        finally
        {
            await client.DisconnectAsync(true);
        }
    }
}
