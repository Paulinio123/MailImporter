using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GIP.Core.Services
{
    /// <summary>
    /// Background service that polls IMAP mailboxes (MS Exchange) registered in MailBox (Type=imap),
    /// fetches unread from Invoices_In, Orders_In, OrderConfirmations_In, and ingests via ImapFetchService.
    /// Same pattern as Gmail (EmailFetchBackgroundService) and Outlook – run with GIP.WebApi only.
    /// Works when the WebAPI can reach the Exchange server (e.g. on-prem or VPN).
    /// </summary>
    public class ImapFetchBackgroundService : BackgroundService
    {
        private readonly ILogger<ImapFetchBackgroundService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private static readonly SemaphoreSlim _lock = new(1, 1);

        public ImapFetchBackgroundService(
            ILogger<ImapFetchBackgroundService> logger,
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var intervalSeconds = _configuration.GetValue("ImapFetch:PollIntervalSeconds", 300);
            _logger.LogInformation("IMAP Fetch Background Service started. Poll interval: {Seconds}s", intervalSeconds);

            while (!stoppingToken.IsCancellationRequested)
            {
                await _lock.WaitAsync(stoppingToken);
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var fetchService = scope.ServiceProvider.GetRequiredService<IImapFetchService>();
                    var result = await fetchService.FetchAsync(null, null, stoppingToken);
                    if (result.MailboxesProcessed > 0 || result.Errors.Count > 0)
                        _logger.LogInformation("IMAP Fetch run: mailboxes={Mailboxes}, messages={Messages}, errors={Errors}",
                            result.MailboxesProcessed, result.MessagesProcessed, result.Errors.Count);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "IMAP Fetch run failed.");
                }
                finally
                {
                    _lock.Release();
                }

                await Task.Delay(TimeSpan.FromSeconds(intervalSeconds), stoppingToken);
            }
        }
    }
}
