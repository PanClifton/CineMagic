using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

namespace CineMagic.Common.Logging.Formatters
{
    public class ConsoleLogFormatter : ConsoleFormatter
    {
        public ConsoleLogFormatter() : base(nameof(ConsoleLogFormatter)) { }

        public override void Write<TState>(in LogEntry<TState> logEntry, IExternalScopeProvider? scopeProvider, TextWriter textWriter)
        {
            var logLevel = logEntry.LogLevel;
            var category = GetShortCategory(logEntry.Category);
            var message = logEntry.Formatter(logEntry.State, logEntry.Exception);

            var timestamp = DateTime.Now.ToString("dd/MM/yy HH:mm:ss:fff");

            textWriter.Write($"{timestamp} [{logLevel}] {category}: {message}{Environment.NewLine}");

            if (logEntry.Exception is not null)
            {
                textWriter.Write(logEntry.Exception.ToString());
            }
        }

        private string GetShortCategory(string category)
        {            
            return category.Split('.').Last();
        }
    }
}
