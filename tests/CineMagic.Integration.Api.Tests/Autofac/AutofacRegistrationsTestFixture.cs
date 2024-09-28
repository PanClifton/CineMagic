using Autofac;
using Autofac.Builder;
using CineMagic.Api;
using CineMagic.Api.Application.Validators;
using CineMagic.Common.Utils.Factory;
using Microsoft.Extensions.Hosting;

namespace CineMagic.Integration.Api.Tests.Autofac
{
    public class AutofacRegistrationsTestFixture
    {
        public IFactory<Type, IApiRequestValidator> RequestValidatorFactory;
        public IContainer Container { get; }

        public AutofacRegistrationsTestFixture()
        {
            Container = GetContainer();
            RequestValidatorFactory = Container.Resolve<IFactory<Type, IApiRequestValidator>>();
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
