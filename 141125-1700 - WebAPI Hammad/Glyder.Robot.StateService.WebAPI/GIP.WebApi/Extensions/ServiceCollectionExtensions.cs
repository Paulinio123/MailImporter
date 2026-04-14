using AutoMapper;
using GIP.Core.DataAccess;
using GIP.Core.Logger;
using GIP.Core.Repositories;
using GIP.Core.Repositories.Factories;
using GIP.Core.Repositories.Factories.Interfaces;
using GIP.Core.Repositories.Implementation;
using GIP.Core.Services;
using GIP.Core.Services.Implementation;
using GIP.Core.Services.Gmail;
using GIP.WebApi.Filters;
using GIP.WebApi.Infrastructure;
using GIP.WebApi.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace GIP.WebApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Database Context with connection pooling limits
        var connectionString = configuration.GetConnectionString("Default") ?? "";
        services.AddDbContext<DataContext>(options =>
        options
            .UseLazyLoadingProxies()
            .UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
                sqlOptions.CommandTimeout(300); // 5 minutes for long-running queries
            })
            .EnableSensitiveDataLogging(false) // Disable in production
            .EnableServiceProviderCaching() // Cache service provider for better performance
            .EnableDetailedErrors(false)); // Disable detailed errors in production

        // SignalR with detailed errors
        services.AddSignalR(options =>
        {
            options.EnableDetailedErrors = true; // Helpful for debugging
        });

        // CORS Policies
        services.AddCors(options =>
        {
            var allowedOrigins = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "http://localhost:3000",
                "https://localhost:3000",
                "http://127.0.0.1:3000",
                "https://127.0.0.1:3000",
                "http://213.136.79.217:3000",
                "http://217.154.233.221:3000",
                "https://mailimporter.cimonline.eu"
            };

            // Policy for regular API requests
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy
                    .SetIsOriginAllowed(origin =>
                        (!string.IsNullOrWhiteSpace(origin) && allowedOrigins.Contains(origin)) ||
                        (!string.IsNullOrWhiteSpace(origin) && origin.StartsWith("chrome-extension://", StringComparison.OrdinalIgnoreCase)))
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });

            // Policy for SignalR (needs credentials for authentication)
            options.AddPolicy("SignalRCors", policy =>
            {
                policy.SetIsOriginAllowed(origin =>
                        (!string.IsNullOrWhiteSpace(origin) && allowedOrigins.Contains(origin)) ||
                        (!string.IsNullOrWhiteSpace(origin) && origin.StartsWith("chrome-extension://", StringComparison.OrdinalIgnoreCase)))
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials(); // SignalR needs credentials for JWT token authentication
            });
        });

        // Controllers with Newtonsoft JSON
        services
            .AddControllers()
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
            });

        // Swagger/OpenAPI
        services.AddSwaggerGen(setup =>
        {
            setup.SwaggerDoc("v1", new OpenApiInfo { Title = configuration["Swagger:ApiName"], Version = "v1" });

            // XML Comments
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            setup.IncludeXmlComments(xmlPath);
            setup.OperationFilter<FileUploadOperation>();

            // JWT Bearer Auth in Swagger
            const string scheme = JwtBearerDefaults.AuthenticationScheme;
            var securityScheme = new OpenApiSecurityScheme
            {
                Description = "Enter 'token'",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            };
            setup.AddSecurityDefinition(scheme, securityScheme);
            setup.AddSecurityRequirement(_ => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(scheme)] = new System.Collections.Generic.List<string>()
            });
        });

        // JWT Authentication with SignalR support
        var appSettingsSection = configuration.GetSection("Authentication");
        var appSettings = new AuthenicationSettings();
        appSettingsSection?.Bind(appSettings);

        // Also check JWT section for compatibility
        var jwtSettings = configuration.GetSection("Jwt");
        var jwtKey = jwtSettings["Key"] ?? appSettings?.Secret ?? "";
        var key = Encoding.UTF8.GetBytes(jwtKey);

        services
            .AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    // Support both legacy UsersController tokens (no issuer/audience)
                    // and new company tokens (with issuer/audience) by not enforcing them.
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"]
                };

                // JWT Events with SignalR support + cookie-based JWT (company login uses auth_token cookie)
                x.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var principal = context.Principal;
                        var nameId = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                        // Company JWT (Auth/login): sub/NameIdentifier is email. Legacy User JWT: NameIdentifier is numeric Id.
                        bool isCompanyToken = !string.IsNullOrEmpty(nameId) && !int.TryParse(nameId, out _);
                        if (isCompanyToken)
                        {
                            context.HttpContext.User = principal;
                            return;
                        }
                        var authService = context.HttpContext.RequestServices.GetService<IAuthService>();
                        if (authService != null)
                        {
                            if (await authService.IsTokenValidatedAsync(principal))
                                context.HttpContext.User = principal;
                            else
                                context.Fail("Unauthorized");
                        }
                    },
                    // SignalR + cookie-based JWT support
                    OnMessageReceived = context =>
                    {
                        var path = context.HttpContext.Request.Path;

                        // 1) SignalR negotiate: allow without token
                        if (path.StartsWithSegments("/hubs/outlook/negotiate") ||
                            path.StartsWithSegments("/hubs/gmail/negotiate"))
                        {
                            context.Token = null;
                            return Task.CompletedTask;
                        }

                        // 2) SignalR websockets: token from query string
                        var accessToken = context.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(accessToken) &&
                            (path.StartsWithSegments("/hubs/outlook") || path.StartsWithSegments("/hubs/gmail")))
                        {
                            context.Token = accessToken;
                            return Task.CompletedTask;
                        }

                        // 3) Normal API calls: use auth_token cookie only when no Authorization header is sent
                        var hasAuthHeader = !string.IsNullOrEmpty(context.Request.Headers.Authorization);
                        if (string.IsNullOrEmpty(context.Token) && !hasAuthHeader &&
                            context.Request.Cookies.TryGetValue("auth_token", out var cookieToken) &&
                            !string.IsNullOrEmpty(cookieToken))
                        {
                            context.Token = cookieToken;
                        }

                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        var path = context.Request.Path;
                        // Don't fail on negotiation requests
                        if (path.StartsWithSegments("/hubs/outlook/negotiate") || 
                            path.StartsWithSegments("/hubs/gmail/negotiate"))
                        {
                            context.NoResult();
                            return Task.CompletedTask;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

        services.Configure<AuthenicationSettings>(appSettingsSection);

        // HttpClient injection with proper timeout configuration
        services.AddHttpClient();

        // Configure named HttpClient for OutlookEmailService with longer timeout
        services.AddHttpClient<OutlookEmailService>(client =>
        {
            client.Timeout = TimeSpan.FromMinutes(5); // 5 minute timeout for API calls
            client.DefaultRequestHeaders.Add("User-Agent", "GIP-WebAPI/1.0");
        })
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            MaxConnectionsPerServer = 10,
            AllowAutoRedirect = true
        })
        .SetHandlerLifetime(TimeSpan.FromMinutes(5));

        // Configure named HttpClient for OutlookWebhookService
        services.AddHttpClient<OutlookWebhookService>(client =>
        {
            client.Timeout = TimeSpan.FromMinutes(2);
            client.DefaultRequestHeaders.Add("User-Agent", "GIP-WebAPI/1.0");
        })
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            MaxConnectionsPerServer = 10,
            AllowAutoRedirect = true
        })
        .SetHandlerLifetime(TimeSpan.FromMinutes(5));

        // Configure named HttpClient for InvoiceAIService with longer timeout for AI API calls
        services.AddHttpClient<InvoiceAIService>(client =>
        {
            client.Timeout = TimeSpan.FromMinutes(5); // 5 minute timeout for AI API calls
            client.DefaultRequestHeaders.Add("User-Agent", "GIP-WebAPI/1.0");
        })
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            MaxConnectionsPerServer = 10,
            AllowAutoRedirect = true
        })
        .SetHandlerLifetime(TimeSpan.FromMinutes(5));

        // Fallback: Register HttpClient for services that inject it directly
        services.AddScoped<System.Net.Http.HttpClient>(provider =>
        {
            var factory = provider.GetRequiredService<IHttpClientFactory>();
            return factory.CreateClient();
        });

        // Dependency Injection
        services
            .AddScoped(typeof(IRepository<>), typeof(BaseRepository<>))
            .AddScoped<IConnectionStringFactory, ConnectionStringFactory>()
            .AddScoped<ITaskSqlRepository, TaskSqlRepository>()
            .AddScoped<IOriginalSqlRepository, OriginalSqlRepository>()
            .AddScoped<IProcessConfigurationSqlRepository, ProcessConfigurationSqlRepository>()
            .AddScoped<ITaskTrailSqlRepository, TaskTrailSqlRepository>()
            .AddScoped<ICheckSqlRepository, CheckSqlRepository>()
            .AddScoped<ITaskService, TaskService>()
            .AddScoped<ICheckService, CheckService>()
            .AddScoped<IAuthService, AuthService>()
            .AddScoped<OutlookEmailService>() // Uses named HttpClient from AddHttpClient above
            .AddSingleton<OutlookWebhookService>() // Singleton so controller + background can both use it
            .AddScoped<GmailEmailService>()
            .AddScoped<InvoiceProcessingService>()
            .AddScoped<InvoiceDetectionService>()
            .AddScoped<InvoiceAIService>() // Uses named HttpClient from AddHttpClient above
            .AddScoped<AttachmentHelper>()
            .AddScoped<ImapEmailIngestService>()
            .AddScoped<IImapFetchService, ImapFetchService>()
            .AddScoped<ImapEmailService>()
            .AddScoped<IEmailMoveService, EmailMoveService>()
            .AddScoped<OrganizationService>()
            .AddHostedService<EmailFetchBackgroundService>()
            .AddHostedService<ImapFetchBackgroundService>()
            .AddHostedService(provider => provider.GetRequiredService<OutlookWebhookService>()) // Register as hosted service too
            .AddScoped<DbContext>(provider => (DataContext)provider.GetService(typeof(DataContext)))
            .AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

        // AutoMapper
        services.AddAutoMapper(_ => { }, typeof(GIP.Core.Services.MappingProfile).Assembly);

        // Infrastructure Services
        services.AddScoped<DatabaseInitializer>();
        services.AddScoped<DatabaseSeeder>();

        return services;
    }
}

