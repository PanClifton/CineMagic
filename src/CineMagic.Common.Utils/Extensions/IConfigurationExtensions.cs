using Microsoft.Extensions.Configuration;

namespace CineMagic.Common.Utils.Extensions
{
    public static class IConfigurationExtensions
    {
        public static TConfiguration GetConfiguration<TConfiguration>(this IConfiguration configuration) where TConfiguration : new()
        {
            var options = new TConfiguration();
            configuration.GetSection(typeof(TConfiguration).Name).Bind(options);

            return options;
        }
    }
}
