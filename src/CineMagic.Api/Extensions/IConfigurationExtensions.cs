namespace CineMagic.Api.Extensions
{
    internal static class IConfigurationExtensions
    {
        internal static TOptions GetOptions<TOptions>(this IConfiguration configuration) where TOptions : new()
        {
            var options = new TOptions();
            configuration.GetSection(typeof(TOptions).Name).Bind(options);

            return options;
        }
    }
}
