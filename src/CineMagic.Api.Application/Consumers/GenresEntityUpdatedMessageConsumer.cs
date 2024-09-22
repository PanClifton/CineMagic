using CineMagic.Models.Messaging;
using MassTransit;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CineMagic.Api.Application.Consumers
{
    public class GenresEntityUpdatedMessageConsumer : IConsumer<GenresEntityUpdatedMessage>
    {
        private readonly ILogger<GenresEntityUpdatedMessageConsumer> _logger;

        public GenresEntityUpdatedMessageConsumer(ILogger<GenresEntityUpdatedMessageConsumer> logger)
        {
            _logger = logger;
        }

        public Task Consume(ConsumeContext<GenresEntityUpdatedMessage> context)
        {
            var json = JsonConvert.SerializeObject(context.Message, Formatting.Indented);
            _logger.LogInformation($"[{DateTime.Now}] : Message received: {Environment.NewLine}{json}");
            return Task.CompletedTask;
        }
    }
}
