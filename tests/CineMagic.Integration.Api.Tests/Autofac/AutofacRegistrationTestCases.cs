using Autofac;
using CineMagic.Api.Application.Dispatcher;
using CineMagic.Api.Application.Handlers.Rents.CreateRent;
using CineMagic.Api.Application.Managers;
using CineMagic.Api.Application.Validators;
using CineMagic.Common.Utils.Factory;
using FluentResults;
using MediatR;
using System.Reflection;

namespace CineMagic.Integration.Api.Tests.Autofac
{
    internal static class AutofacRegistrationTestCases
    {
        public static TheoryData<Type> ApiValidatableRequestTestData()
        {
            var assembly = Assembly.Load("CineMagic.Api.Application");

            var theoryData = new TheoryData<Type>();

            foreach (var type in assembly.GetTypes()
                                            .Where(t => typeof(IApiValidatableRequest)
                                            .IsAssignableFrom(t) && t.IsClass && !t.IsAbstract))
            {
                theoryData.Add(type);
            }

            return theoryData;
        }

        public static TheoryData<Type, Type> ValidatorRegistrationTestData()
        {
            return new TheoryData<Type, Type>()
            {
                {

                  typeof(CreateRentRequest),
                  typeof(CreateRentRequestValidator)
                }
            };
        }

        public static TheoryData<Type, Func<IContainer, Type, object>, Type> ApplicationRegistrationsTestData()
        {
            Func<IContainer, Type, object> resolver = (container, resolvedType) => container.Resolve(resolvedType);

            return new TheoryData<Type, Func<IContainer, Type, object>, Type>()
            {
                {
                  typeof(IApiRequestDispatcher),
                  resolver,
                  typeof(ApiRequestDispatcher)
                },
                {
                  typeof(IFactory<Type, IApiRequestValidator>),
                  resolver,
                  typeof(Factory<Type, IApiRequestValidator>)
                },
                {
                  typeof(IRequestHandler<CreateRentRequest, Result<Unit>>),
                  resolver,
                  typeof(CreateRentRequestHandler)
                }
            };
        }
    }
}
