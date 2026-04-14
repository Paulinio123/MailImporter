using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GIP.Core.DataAccess;
using GIP.WebApi.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GIP.WebApi.Controllers
{
    /// <summary>
    /// Dashboard analytics endpoints for summary cards and charts.
    /// All endpoints require a userId query parameter to scope data to the logged-in user.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly DataContext _db;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(DataContext db, ILogger<DashboardController> logger)
        {
            _db = db;
            _logger = logger;
        }

        /// <summary>
        /// Summary stats for all dashboard cards:
        /// - totalEmails: all-time imported emails (all providers)
        /// - thisWeekEmails: emails imported in the last 7 days
        /// - weeklyGrowth: % change vs the prior 7-day period
        /// - successRate: % of invoices that have extracted data
        /// - successRateGrowth: change in success rate vs prior 7-day period
        /// </summary>
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats([FromQuery] int? userId = null)
        {
            var scoped = await UserScopeResolver.ResolveScopedUserIdAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;

            var effectiveUserId = scoped.scopedUserId!.Value;
            var effectiveUserEmail = await GetScopedUserEmailAsync(effectiveUserId);

            try
            {
                var now = DateTime.UtcNow;
                var thisWeekStart = now.AddDays(-7);
                var prevWeekStart = now.AddDays(-14);

                // Resolve the user's email addresses per provider from MailBox table
                var mailboxes = await _db.MailBoxes
                    .AsNoTracking()
                    .Where(m => m.UserId == effectiveUserId && (m.Type == "gmail" || m.Type == "outlook"))
                    .Select(m => new { m.Type, m.Email })
                    .ToListAsync();

                var gmailEmails = mailboxes.Where(m => m.Type == "gmail").Select(m => m.Email).ToList();
                var outlookEmails = mailboxes.Where(m => m.Type == "outlook").Select(m => m.Email).ToList();

                // ── All-time totals ──────────────────────────────────────────────
                var gmailTotal = gmailEmails.Any()
                    ? await _db.Emails.AsNoTracking().CountAsync(e => gmailEmails.Contains(e.UserEmail))
                    : 0;
                var outlookTotal = outlookEmails.Any()
                    ? await _db.OutlookEmails.AsNoTracking().CountAsync(e => outlookEmails.Contains(e.UserEmail))
                    : 0;
                var imapTotal = await _db.ImapEmails.AsNoTracking().CountAsync(e => e.UserId == effectiveUserId);
                var totalEmails = gmailTotal + outlookTotal + imapTotal;

                // ── This-week totals (last 7 days) ───────────────────────────────
                var gmailThisWeek = gmailEmails.Any()
                    ? await _db.Emails.AsNoTracking().CountAsync(e => gmailEmails.Contains(e.UserEmail) && e.FetchedAt >= thisWeekStart)
                    : 0;
                var outlookThisWeek = outlookEmails.Any()
                    ? await _db.OutlookEmails.AsNoTracking().CountAsync(e => outlookEmails.Contains(e.UserEmail) && e.CreatedAt >= thisWeekStart)
                    : 0;
                var imapThisWeek = await _db.ImapEmails.AsNoTracking().CountAsync(e => e.UserId == effectiveUserId && e.CreatedAt >= thisWeekStart);
                var thisWeekEmails = gmailThisWeek + outlookThisWeek + imapThisWeek;

                // ── Previous-week totals (days 8-14) ─────────────────────────────
                var gmailPrevWeek = gmailEmails.Any()
                    ? await _db.Emails.AsNoTracking().CountAsync(e => gmailEmails.Contains(e.UserEmail) && e.FetchedAt >= prevWeekStart && e.FetchedAt < thisWeekStart)
                    : 0;
                var outlookPrevWeek = outlookEmails.Any()
                    ? await _db.OutlookEmails.AsNoTracking().CountAsync(e => outlookEmails.Contains(e.UserEmail) && e.CreatedAt >= prevWeekStart && e.CreatedAt < thisWeekStart)
                    : 0;
                var imapPrevWeek = await _db.ImapEmails.AsNoTracking().CountAsync(e => e.UserId == effectiveUserId && e.CreatedAt >= prevWeekStart && e.CreatedAt < thisWeekStart);
                var prevWeekEmails = gmailPrevWeek + outlookPrevWeek + imapPrevWeek;

                // Weekly growth %
                double weeklyGrowth = prevWeekEmails > 0
                    ? Math.Round((double)(thisWeekEmails - prevWeekEmails) / prevWeekEmails * 100, 1)
                    : (thisWeekEmails > 0 ? 100.0 : 0.0);

                // ── Success rate ─────────────────────────────────────────────────
                // Keep these as IQueryable<int> — never call ToListAsync().
                // EF Core will embed them as SQL subqueries:
                //   IN (SELECT [Id] FROM [Emails] WHERE [UserEmail] IN ('a@b.com'))
                // instead of loading thousands of IDs into memory and generating a huge
                //   IN (1, 2, 3, … 450)  clause for every invoice COUNT query.
                var gmailEmailIds   = _db.Emails.AsNoTracking()
                                          .Where(e => gmailEmails.Contains(e.UserEmail))
                                          .Select(e => e.Id);
                var outlookEmailIds = _db.OutlookEmails.AsNoTracking()
                                          .Where(e => outlookEmails.Contains(e.UserEmail))
                                          .Select(e => e.Id);
                var imapEmailIds    = _db.ImapEmails.AsNoTracking()
                                          .Where(e => e.UserId == effectiveUserId)
                                          .Select(e => e.Id);

                var totalInvoices = await _db.Invoices.AsNoTracking().CountAsync(i =>
                    (i.EmailType == "gmail" && gmailEmailIds.Contains(i.EmailId)) ||
                    (i.EmailType == "outlook" && outlookEmailIds.Contains(i.EmailId)) ||
                    (i.EmailType == "imap" && imapEmailIds.Contains(i.EmailId)));

                var successfulInvoices = await _db.Invoices.AsNoTracking().CountAsync(i =>
                    (i.InvoiceItemsJson != null || i.HeaderInfoJson != null) &&
                    ((i.EmailType == "gmail" && gmailEmailIds.Contains(i.EmailId)) ||
                     (i.EmailType == "outlook" && outlookEmailIds.Contains(i.EmailId)) ||
                     (i.EmailType == "imap" && imapEmailIds.Contains(i.EmailId))));

                double successRate = totalInvoices > 0
                    ? Math.Round((double)successfulInvoices / totalInvoices * 100, 1)
                    : 0.0;

                // Success rate growth: compare this-week invoices vs previous-week invoices
                var invoicesThisWeek = await _db.Invoices.AsNoTracking().CountAsync(i =>
                    i.CreatedAt >= thisWeekStart &&
                    ((i.EmailType == "gmail" && gmailEmailIds.Contains(i.EmailId)) ||
                     (i.EmailType == "outlook" && outlookEmailIds.Contains(i.EmailId)) ||
                     (i.EmailType == "imap" && imapEmailIds.Contains(i.EmailId))));

                var successfulThisWeek = await _db.Invoices.AsNoTracking().CountAsync(i =>
                    i.CreatedAt >= thisWeekStart &&
                    (i.InvoiceItemsJson != null || i.HeaderInfoJson != null) &&
                    ((i.EmailType == "gmail" && gmailEmailIds.Contains(i.EmailId)) ||
                     (i.EmailType == "outlook" && outlookEmailIds.Contains(i.EmailId)) ||
                     (i.EmailType == "imap" && imapEmailIds.Contains(i.EmailId))));

                var invoicesPrevWeek = await _db.Invoices.AsNoTracking().CountAsync(i =>
                    i.CreatedAt >= prevWeekStart && i.CreatedAt < thisWeekStart &&
                    ((i.EmailType == "gmail" && gmailEmailIds.Contains(i.EmailId)) ||
                     (i.EmailType == "outlook" && outlookEmailIds.Contains(i.EmailId)) ||
                     (i.EmailType == "imap" && imapEmailIds.Contains(i.EmailId))));

                var successfulPrevWeek = await _db.Invoices.AsNoTracking().CountAsync(i =>
                    i.CreatedAt >= prevWeekStart && i.CreatedAt < thisWeekStart &&
                    (i.InvoiceItemsJson != null || i.HeaderInfoJson != null) &&
                    ((i.EmailType == "gmail" && gmailEmailIds.Contains(i.EmailId)) ||
                     (i.EmailType == "outlook" && outlookEmailIds.Contains(i.EmailId)) ||
                     (i.EmailType == "imap" && imapEmailIds.Contains(i.EmailId))));

                double successRateThisWeek = invoicesThisWeek > 0
                    ? Math.Round((double)successfulThisWeek / invoicesThisWeek * 100, 1)
                    : 0.0;
                double successRatePrevWeek = invoicesPrevWeek > 0
                    ? Math.Round((double)successfulPrevWeek / invoicesPrevWeek * 100, 1)
                    : 0.0;
                double successRateGrowth = Math.Round(successRateThisWeek - successRatePrevWeek, 1);

                return Ok(new
                {
                    totalEmails,
                    thisWeekEmails,
                    weeklyGrowth,
                    successRate,
                    successRateGrowth,
                    totalInvoices,
                    successfulInvoices,
                    scope = new
                    {
                        scopedUserId = effectiveUserId,
                        scopedUserEmail = effectiveUserEmail
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dashboard stats failed for effective userId {UserId}.", effectiveUserId);
                return ApiErrorHelper.ServerError("DashboardStatsFailed", "Could not load dashboard stats. Please try again.", ex.Message);
            }
        }

        /// <summary>
        /// Email volume by day for the last N days (default 7), grouped by provider.
        /// Returns labels (day names) and per-provider daily counts for line/area charts.
        /// </summary>
        [HttpGet("email-volume")]
        public async Task<IActionResult> GetEmailVolume([FromQuery] int? userId = null, [FromQuery] int days = 7)
        {
            if (days < 1 || days > 90)
                days = 7;

            var scoped = await UserScopeResolver.ResolveScopedUserIdAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;

            var effectiveUserId = scoped.scopedUserId!.Value;
            var effectiveUserEmail = await GetScopedUserEmailAsync(effectiveUserId);

            try
            {
                var today = DateTime.UtcNow.Date;
                var startDate = today.AddDays(-(days - 1));
                var endDate = today.AddDays(1); // exclusive upper bound (includes all of today)

                var mailboxes = await _db.MailBoxes
                    .AsNoTracking()
                    .Where(m => m.UserId == effectiveUserId && (m.Type == "gmail" || m.Type == "outlook"))
                    .Select(m => new { m.Type, m.Email })
                    .ToListAsync();

                var gmailEmails = mailboxes.Where(m => m.Type == "gmail").Select(m => m.Email).ToList();
                var outlookEmails = mailboxes.Where(m => m.Type == "outlook").Select(m => m.Email).ToList();

                // Gmail: group by date using FetchedAt
                List<DailyCount> gmailCounts;
                if (gmailEmails.Any())
                {
                    gmailCounts = await _db.Emails
                        .AsNoTracking()
                        .Where(e => gmailEmails.Contains(e.UserEmail) && e.FetchedAt >= startDate && e.FetchedAt < endDate)
                        .GroupBy(e => e.FetchedAt.Date)
                        .Select(g => new DailyCount { Date = g.Key, Count = g.Count() })
                        .ToListAsync();
                }
                else
                {
                    gmailCounts = new List<DailyCount>();
                }

                // Outlook: group by fetch date using CreatedAt
                List<DailyCount> outlookCounts;
                if (outlookEmails.Any())
                {
                    outlookCounts = await _db.OutlookEmails
                        .AsNoTracking()
                        .Where(e => outlookEmails.Contains(e.UserEmail) && e.CreatedAt >= startDate && e.CreatedAt < endDate)
                        .GroupBy(e => e.CreatedAt.Date)
                        .Select(g => new DailyCount { Date = g.Key, Count = g.Count() })
                        .ToListAsync();
                }
                else
                {
                    outlookCounts = new List<DailyCount>();
                }

                // IMAP/Exchange: group by date using CreatedAt
                var imapCounts = await _db.ImapEmails
                    .AsNoTracking()
                    .Where(e => e.UserId == effectiveUserId && e.CreatedAt >= startDate && e.CreatedAt < endDate)
                    .GroupBy(e => e.CreatedAt.Date)
                    .Select(g => new DailyCount { Date = g.Key, Count = g.Count() })
                    .ToListAsync();

                // Build a day-by-day series aligned to labels
                var labels = new List<string>();
                var gmailData = new List<int>();
                var outlookData = new List<int>();
                var exchangeData = new List<int>();

                for (int i = 0; i < days; i++)
                {
                    var day = startDate.AddDays(i);
                    labels.Add(day.ToString("ddd")); // "Mon", "Tue", ...

                    gmailData.Add(gmailCounts.FirstOrDefault(x => x.Date == day)?.Count ?? 0);
                    outlookData.Add(outlookCounts.FirstOrDefault(x => x.Date == day)?.Count ?? 0);
                    exchangeData.Add(imapCounts.FirstOrDefault(x => x.Date == day)?.Count ?? 0);
                }

                return Ok(new
                {
                    labels,
                    datasets = new[]
                    {
                        new { provider = "gmail",    label = "Gmail",    data = gmailData },
                        new { provider = "outlook",  label = "Outlook",  data = outlookData },
                        new { provider = "exchange", label = "Exchange", data = exchangeData }
                    },
                    scope = new
                    {
                        scopedUserId = effectiveUserId,
                        scopedUserEmail = effectiveUserEmail
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dashboard email volume failed for effective userId {UserId}.", effectiveUserId);
                return ApiErrorHelper.ServerError("DashboardVolumeFailed", "Could not load email volume data. Please try again.", ex.Message);
            }
        }

        /// <summary>
        /// Provider split: total email count and per-provider breakdown (count + %) for a donut chart.
        /// </summary>
        [HttpGet("provider-split")]
        public async Task<IActionResult> GetProviderSplit([FromQuery] int? userId = null)
        {
            var scoped = await UserScopeResolver.ResolveScopedUserIdAsync(User, _db);
            if (scoped.errorResult != null)
                return scoped.errorResult;

            var effectiveUserId = scoped.scopedUserId!.Value;
            var effectiveUserEmail = await GetScopedUserEmailAsync(effectiveUserId);

            try
            {
                var mailboxes = await _db.MailBoxes
                    .AsNoTracking()
                    .Where(m => m.UserId == effectiveUserId && (m.Type == "gmail" || m.Type == "outlook"))
                    .Select(m => new { m.Type, m.Email })
                    .ToListAsync();

                var gmailEmails = mailboxes.Where(m => m.Type == "gmail").Select(m => m.Email).ToList();
                var outlookEmails = mailboxes.Where(m => m.Type == "outlook").Select(m => m.Email).ToList();

                var gmailCount = gmailEmails.Any()
                    ? await _db.Emails.AsNoTracking().CountAsync(e => gmailEmails.Contains(e.UserEmail))
                    : 0;
                var outlookCount = outlookEmails.Any()
                    ? await _db.OutlookEmails.AsNoTracking().CountAsync(e => outlookEmails.Contains(e.UserEmail))
                    : 0;
                var exchangeCount = await _db.ImapEmails.AsNoTracking().CountAsync(e => e.UserId == effectiveUserId);

                var total = gmailCount + outlookCount + exchangeCount;

                double GmailPct    = total > 0 ? Math.Round((double)gmailCount    / total * 100, 1) : 0.0;
                double OutlookPct  = total > 0 ? Math.Round((double)outlookCount  / total * 100, 1) : 0.0;
                double ExchangePct = total > 0 ? Math.Round((double)exchangeCount / total * 100, 1) : 0.0;

                return Ok(new
                {
                    total,
                    providers = new[]
                    {
                        new { name = "gmail",    label = "Gmail",    count = gmailCount,    percentage = GmailPct    },
                        new { name = "outlook",  label = "Outlook",  count = outlookCount,  percentage = OutlookPct  },
                        new { name = "exchange", label = "Exchange", count = exchangeCount, percentage = ExchangePct }
                    },
                    scope = new
                    {
                        scopedUserId = effectiveUserId,
                        scopedUserEmail = effectiveUserEmail
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dashboard provider split failed for effective userId {UserId}.", effectiveUserId);
                return ApiErrorHelper.ServerError("DashboardSplitFailed", "Could not load provider split data. Please try again.", ex.Message);
            }
        }

        private async Task<string?> GetScopedUserEmailAsync(Guid scopedUserId)
        {
            return await _db.ScansysUsers
                .AsNoTracking()
                .Where(u => u.Id == scopedUserId)
                .Select(u => u.Email)
                .FirstOrDefaultAsync();
        }

        // Concrete type used for EF Core GroupBy projections (anonymous types cannot be used
        // across the if/else branches that must share a List<T> variable).
        private sealed class DailyCount
        {
            public DateTime Date  { get; set; }
            public int      Count { get; set; }
        }
    }
}
