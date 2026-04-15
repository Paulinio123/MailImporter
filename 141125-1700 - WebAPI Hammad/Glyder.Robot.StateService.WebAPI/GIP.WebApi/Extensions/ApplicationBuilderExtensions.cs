using GIP.Core.Logger;
using GIP.Core.Services.Hubs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Net;

namespace GIP.WebApi.Extensions;

public static class ApplicationBuilderExtensions
{
    public static WebApplication UseApplicationMiddleware(this WebApplication app, IConfiguration configuration)
    {
        app.UseMiddleware<GIP.WebApi.Middleware.ApiExceptionMiddleware>();

        // Forwarded Headers - required when behind IIS/reverse proxy so Scheme and Host are correct
        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost,
            KnownProxies = { IPAddress.Loopback, IPAddress.IPv6Loopback }
        });

        // Development vs Production
        if (configuration["DebugMode"] == "true" || configuration["DebugMode"] == "True")
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseHsts();
        }

        // Custom Logger
        var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
        app.Services.GetRequiredService<ILoggerFactory>()
            .AddProvider(new LoggerDatabaseProvider(scopeFactory));

        // Swagger
        app.UseSwagger();
        app.UseSwaggerUI(setup =>
        {
            // Absolute path + cache buster avoids stale cached invalid definitions in browser.
            var swaggerJsonUrl = $"/swagger/v1/swagger.json?v={DateTime.UtcNow.Ticks}";
            setup.SwaggerEndpoint(swaggerJsonUrl, configuration["Swagger:ApiName"]);
            setup.RoutePrefix = string.Empty;
        });

        // Static Files - Serve Outlook attachments
        var attachmentsPath = Path.Combine(Directory.GetCurrentDirectory(), "Attachments");
        if (!Directory.Exists(attachmentsPath))
            Directory.CreateDirectory(attachmentsPath);

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(attachmentsPath),
            RequestPath = "/attachments"
        });

        // Static Files - Serve Gmail attachments
        var gmailAttachmentsPath = Path.Combine(Directory.GetCurrentDirectory(), "GmailAttachments");
        if (!Directory.Exists(gmailAttachmentsPath))
            Directory.CreateDirectory(gmailAttachmentsPath);

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(gmailAttachmentsPath),
            RequestPath = "/GmailAttachments"
        });

        // Static Files - Serve IMAP-ingested attachments (ImapAttachments\{mailbox}\file on disk → /ImapAttachments/{mailbox}/file)
        var imapAttachmentsPath = Path.Combine(Directory.GetCurrentDirectory(), "ImapAttachments");
        if (!Directory.Exists(imapAttachmentsPath))
            Directory.CreateDirectory(imapAttachmentsPath);

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(imapAttachmentsPath),
            RequestPath = "/ImapAttachments"
        });

        // HTTPS Redirection
        app.UseHttpsRedirection();

        // Routing
        app.UseRouting();

        // CORS - must run after routing and before auth/endpoints
        app.UseCors("AllowFrontend");

        // Authentication & Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        // Map Controllers
        app.MapControllers();

        // Map SignalR Hubs with specific CORS policy that allows credentials
        app.MapHub<OutlookEmailHub>("/hubs/outlook").RequireCors("SignalRCors");
        app.MapHub<GmailEmailHub>("/hubs/gmail").RequireCors("SignalRCors");

        return app;
    }
}

