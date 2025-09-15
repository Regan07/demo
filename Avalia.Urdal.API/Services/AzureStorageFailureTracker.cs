using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Microsoft.Extensions.Configuration;

namespace Avalia.Urdal.API.Services;

public class AzureStorageFailureTracker : IAzureStorageFailureTracker
{
    private readonly IConfiguration _configuration;
    private readonly ISmtpConfiguration _smtpConfiguration;
    private static readonly Dictionary<string, List<DateTime>> _failures = new();
    private static readonly object _lock = new object();

    public AzureStorageFailureTracker(IConfiguration configuration,
    ISmtpConfiguration smtpConfiguration)
    {
        _configuration = configuration;
        _smtpConfiguration = smtpConfiguration;
    }

    public async Task RecordFailure(string operation, Exception exception)
    {
        await SendAlert(operation, exception);
    }

    private async Task SendAlert(string operation, Exception exception)
    {
        var recipients = _configuration.GetSection("AzureStorage:AlertEmailRecipients").Get<string[]>();
        var subject = "Azure Storage Failure Alert";
        var body = $"Azure Storage operation '{operation}' has failed multiple times within the last minute.\n\nError: {exception.Message}\n\nTime: {DateTime.Now}";
        MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, recipients.ToList(), null, null, subject, body, null);
    }
}
