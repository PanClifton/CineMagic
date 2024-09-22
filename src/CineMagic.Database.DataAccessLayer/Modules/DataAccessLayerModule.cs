using Autofac;
using MediatR.Extensions.Autofac.DependencyInjection.Builder;
using MediatR.Extensions.Autofac.DependencyInjection;
using AutoMapper.Contrib.Autofac.DependencyInjection;
using CineMagic.Database.DataAccessLayer.Mappig;
using CineMagic.Database.DataAccessLayer.Commands.Entities.DeleteEntity;
using CineMagic.Database.DataAccessLayer.Commands.Entities.GetAllEntities;

namespace CineMagic.Database.DataAccessLayer.Modules
{
    public class DataAccessLayerModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            var configuration = MediatRConfigurationBuilder
                   .Create(typeof(IDataRequestDispatcher).Assembly)
                   .WithAllOpenGenericHandlerTypesRegistered()
                   .WithRegistrationScope(RegistrationScope.Scoped)
                   .Build();

            builder.RegisterMediatR(configuration);

            builder
                .RegisterType<DataRequestDispatcher>()
                .As<IDataRequestDispatcher>();

            builder
                .RegisterGeneric(typeof(DeleteEntityCommandHandler<>))
                .AsImplementedInterfaces();
            builder
               .RegisterGeneric(typeof(GetAllEntitiesQueryHandler<>))
               .AsImplementedInterfaces();

            builder.RegisterAutoMapper(typeof(MappingProfile).Assembly);
        }
    }
}
