using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMagic.Common.Utils.Providers
{
    public sealed class OperationDurationLogProvider : IDisposable
    {
        private readonly ILogger _logger;
        private readonly string _measurmentMessage;
        private readonly Stopwatch _stopwatch;

        internal OperationDurationLogProvider(ILogger logger, string measurmentMessage)
        {
            _logger = logger;
            _stopwatch = Stopwatch.StartNew();
            _measurmentMessage = measurmentMessage;
        }

        public void Dispose()
        {
            _stopwatch.Stop();
            _logger.LogInformation("{measurmentMessage} Elapsed time: {elapsedTime}", _measurmentMessage, _stopwatch.Elapsed);
        }
    }
}
