using Autofac;
using Autofac.Builder;
using CineMagic.Api;
using CineMagic.Common.Utils.Factory;
using Microsoft.Extensions.Hosting;

namespace CineMagic.Integration.Api.Tests.Autofac
{
    public class AutofacRegistrationsTestFixture
    {
        public IContainer Container { get; }

        public AutofacRegistrationsTestFixture()
        {
            Container = GetContainer();       
        }

        private static IContainer GetContainer()
        {
            var containerBuilder = new ContainerBuilder();

            var context = new HostBuilderContext(new Dictionary<object, object>());

            AutofacContainer.RegisterServices(context, containerBuilder);
            containerBuilder.RegisterModule<AutofacTestModule>();

            return containerBuilder.Build(ContainerBuildOptions.IgnoreStartableComponents);
        }
    }
}
