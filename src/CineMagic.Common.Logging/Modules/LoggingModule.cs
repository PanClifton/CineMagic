using Autofac;
using CineMagic.Common.Logging.Logger;
using Microsoft.Extensions.Logging;

namespace CineMagic.Common.Logging.Modules
{
    public class LoggingModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            //builder
            //    .RegisterGeneric(typeof(CineMagicLogger<>)).As(typeof(ILogger<>))
            //    .SingleInstance();         
        }
    }
}
