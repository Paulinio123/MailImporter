using GIP.Core.DataModels.Entities;
using GIP.Core.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;

namespace GIP.Core.Logger
{
    public class LoggerDatabaseProvider : ILoggerProvider
    {
        private readonly IServiceScopeFactory _scopeFactory;

        // Legacy constructor for backward compatibility
        public LoggerDatabaseProvider(IRepository<Log> logRepository)
        {
            // This constructor is kept for compatibility but shouldn't be used
            // as it holds a scoped service inappropriately
            _scopeFactory = null;
        }

        // New constructor using IServiceScopeFactory (proper pattern)
        public LoggerDatabaseProvider(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public ILogger CreateLogger(string categoryName)
        {
            return new Logger(categoryName, _scopeFactory);
        }

        public void Dispose()
        {
        }

        public class Logger : ILogger
        {
            private readonly string _categoryName;
            private readonly IServiceScopeFactory _scopeFactory;

            public Logger(string categoryName, IServiceScopeFactory scopeFactory)
            {
                _scopeFactory = scopeFactory;
                _categoryName = categoryName;
            }

            public bool IsEnabled(LogLevel logLevel)
            {
                return true;
            }

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                if (logLevel == LogLevel.Critical || logLevel == LogLevel.Error || logLevel == LogLevel.Warning)
                    RecordMsg(logLevel, eventId, state, exception, formatter);
            }

            private void RecordMsg<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                if (_scopeFactory == null) return; // Skip if using legacy constructor

                // Fire-and-forget async logging to avoid blocking and connection pool exhaustion
                // Use Task.Run to avoid deadlocks and ensure proper disposal
                _ = System.Threading.Tasks.Task.Run(async () =>
                {
                    try
                    {
                        // Create a scope to resolve the scoped repository
                        using (var scope = _scopeFactory.CreateScope())
                        {
                            var repo = scope.ServiceProvider.GetRequiredService<IRepository<Log>>();
                            var log = new Log
                            {
                                LogLevel = logLevel.ToString(),
                                CategoryName = _categoryName,
                                Message = formatter(state, exception),
                                User = "username",
                                Timestamp = DateTime.UtcNow
                            };
                            
                            // Truncate message if too long to prevent database errors
                            if (log.Message != null && log.Message.Length > 4000)
                            {
                                log.Message = log.Message.Substring(0, 4000) + "... [truncated]";
                            }
                            
                            await repo.AddAsync(log); // AddAsync already calls SaveChangesAsync internally
                        }
                    }
                    catch
                    {
                        // Silently fail logging to prevent cascading errors
                        // If database logging fails, we don't want to crash the application
                    }
                });
            }

            public IDisposable BeginScope<TState>(TState state)
            {
                return new NoopDisposable();
            }

            private class NoopDisposable : IDisposable
            {
                public void Dispose()
                {
                }
            }
        }
    }
}
