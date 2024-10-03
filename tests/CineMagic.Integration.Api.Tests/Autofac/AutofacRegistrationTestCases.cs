using Autofac;
using CineMagic.Api.Application.Dispatcher;
using CineMagic.Api.Application.Handlers.Rents.CreateRent;
using FluentResults;
using MediatR;

namespace CineMagic.Integration.Api.Tests.Autofac
{
    internal static class AutofacRegistrationTestCases
    {
        public static TheoryData<Type, Func<IContainer, Type, object>, Type> ApplicationRegistrationsTestData()
        {
            return new TheoryData<Type, Func<IContainer, Type, object>, Type>()
            {
                {
                  typeof(IApiRequestDispatcher),
                  Resolve(),
                  typeof(ApiRequestDispatcher)
                },              
                {
                  typeof(IRequestHandler<CreateRentRequest, Result<Unit>>),
                  Resolve(),
                  typeof(CreateRentRequestHandler)
                }
            };
        }

        private static Func<IContainer, Type, object> Resolve() =>
             (container, typeToResolve) => container.Resolve(typeToResolve);      

    }
}
