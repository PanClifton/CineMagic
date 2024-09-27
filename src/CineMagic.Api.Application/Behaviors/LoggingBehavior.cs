using CineMagic.Common.Utils.Extensions;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CineMagic.Api.Application.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse>  : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        {
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestName = request.GetType().Name;
            _logger.LogDebug("Handler for '{requestName}' triggered with request '{requestBody}'", requestName, JsonConvert.SerializeObject(request, Formatting.Indented));
            TResponse response;
            using (var _ = _logger.MeasureOperationDurationThenLog($"Finished processing request '{requestName}' completed."))
            {
                response = await next().ConfigureAwait(false);
            }
            _logger.LogDebug("Handler for '{requestName}' completed.", requestName);
            return response;
        }
    }
}
