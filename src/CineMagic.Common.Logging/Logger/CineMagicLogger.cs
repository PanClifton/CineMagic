using Microsoft.Extensions.Logging;


namespace CineMagic.Common.Logging.Logger
{
    public class CineMagicLogger<T> : ILogger<T>
    {
        private readonly string _categoryName;

        public CineMagicLogger()
        {
            _categoryName = typeof(T).FullName;
        }

        public IDisposable BeginScope<TState>(TState state)
        {   
            return NullScope.Instance;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            // Enable all log levels for simplicity
            return true;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            if (formatter is null)
            {
                throw new ArgumentNullException(nameof(formatter));
            }

            var message = formatter(state, exception);

            if (string.IsNullOrEmpty(message) && exception == null)
            {
                return;
            }

            var logEntry = $"{DateTime.UtcNow.ToString("o")} [{logLevel}] : {_categoryName} - {message}";

            if (exception is not null)
            {
                logEntry += Environment.NewLine + exception.ToString();
            }

            Console.WriteLine(logEntry);
        }

        private class NullScope : IDisposable
        {
            public static NullScope Instance { get; } = new NullScope();
            public void Dispose() { }
        }
    }
}
