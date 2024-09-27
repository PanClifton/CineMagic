using CineMagic.Common.Utils.Providers;
using Microsoft.Extensions.Logging;

namespace CineMagic.Common.Utils.Extensions
{
    public static class ILoggerExtensions
    {
        public static OperationDurationLogProvider MeasureOperationDurationThenLog(this ILogger me, string operationMeasured) => new OperationDurationLogProvider(me, operationMeasured);
    }
}
