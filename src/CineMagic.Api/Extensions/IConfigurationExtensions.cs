namespace CineMagic.Api.Extensions
{
    internal static class IConfigurationExtensions
    {
        internal static TConfiguration GetConfiguration<TConfiguration>(this IConfiguration configuration) where TConfiguration : new()
        {
            var options = new TConfiguration();
            configuration.GetSection(typeof(TConfiguration).Name).Bind(options);

            return options;
        }
    }
}
