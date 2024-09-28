using Autofac;
using MediatR.Extensions.Autofac.DependencyInjection.Builder;
using MediatR.Extensions.Autofac.DependencyInjection;
using CineMagic.Api.Application.Dispatcher;
using CineMagic.Api.Application.Behaviors;
using CineMagic.Api.Application.Managers;
using CineMagic.Common.Utils.Factory;
using CineMagic.Api.Application.Validators;
using CineMagic.Api.Application.Handlers.Rents.CreateRent;

namespace CineMagic.Api.Application.Modules
{
    public class ApplicationModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            var configuration = MediatRConfigurationBuilder
                   .Create(typeof(IApiRequestDispatcher).Assembly)
                   .WithAllOpenGenericHandlerTypesRegistered()
                   .WithRegistrationScope(RegistrationScope.Scoped)
                   .Build();

            builder.RegisterMediatR(configuration);

            builder
                .RegisterType<ApiRequestDispatcher>()
                .As<IApiRequestDispatcher>().InstancePerLifetimeScope();

            builder
                .RegisterType<AuthUserManager>()
                .As<IAuthUserManager>();
            builder.RegisterGeneric(typeof(LoggingBehavior<,>)).AsImplementedInterfaces();

            RegisterApiRequestsValidation(builder);
        }

        private static void RegisterApiRequestsValidation(ContainerBuilder builder)
        {
            builder
                .RegisterType<CreateRentRequestValidator>()
                .Named<IApiRequestValidator>(nameof(CreateRentRequestValidator));

            builder.Register(RegisterFactory)
                .As<IFactory<Type, IApiRequestValidator>>();
        }

        private static IFactory<Type, IApiRequestValidator> RegisterFactory(IComponentContext context)
        {       
            var validatorsFactory = new Factory<Type, IApiRequestValidator>();

            validatorsFactory.Register(typeof(CreateRentRequest),
                                       context.ResolveNamed<IApiRequestValidator>(nameof(CreateRentRequestValidator)));

            return validatorsFactory;
        }


    }
}
