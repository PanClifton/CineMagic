using Autofac;
using Autofac.Core;
using CineMagic.Api.Application.Handlers.Rents.CreateRent;
using CineMagic.Api.Application.Managers;
using CineMagic.Api.Application.Validators;
using CineMagic.Common.StrongTypes;
using CineMagic.Common.Utils.Factory;
using System.Reflection;

namespace CineMagic.Integration.Api.Tests.Autofac
{
    public class AutofacRegistrationsTests : IClassFixture<AutofacRegistrationsTestFixture>
    {
        private readonly AutofacRegistrationsTestFixture _fixture;

        public AutofacRegistrationsTests(AutofacRegistrationsTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Theory]
        [MemberData(nameof(AutofacRegistrationTestCases.ApiValidatableRequestTestData), MemberType = typeof(AutofacRegistrationTestCases))]
        public void ValidatatorsShouldBeRegisteredForAllValitatableRequests(Type type)
        {
            // act
            Action act = () => _fixture.RequestValidatorFactory.Build(type);

            // assert
            act.Should().NotThrow<InvalidOperationException>();
        }


        [Theory]
        [MemberData(nameof(AutofacRegistrationTestCases.ValidatorRegistrationTestData), MemberType = typeof(AutofacRegistrationTestCases))]
        public void ValidatatorsShouldBeRegisteredForGivenValitatableRequests(Type requestType, Type registeredValidatorType)
        {
            // act
            var registeredValiadtor = _fixture.RequestValidatorFactory.Build(requestType);

            // assert
            registeredValiadtor.GetType().Should().Be(registeredValidatorType);
        }

        [Theory]
        [MemberData(nameof(AutofacRegistrationTestCases.ApplicationRegistrationsTestData), MemberType = typeof(AutofacRegistrationTestCases))]
        public void Processor_RegisterServices_RegistersRequiredComponent(Type resolvedType,
        Func<IContainer, Type, object> resolver, Type expectedType)
        {
            // Arrange + act
            var resolvedObject = resolver(_fixture.Container, resolvedType);
            _fixture.Container.IsRegistered(typeof(IAuthUserManager));
            // Assert
            Assert.IsType(expectedType, resolvedObject);
        }

        [Fact]
        public void Test()
        {
            var result = _fixture.Container.IsRegistered(typeof(IAuthUserManager));
            var resultTwo = _fixture.Container.ComponentRegistry.Registrations.SelectMany(x => x.Services);

            if (_fixture.Container.ComponentRegistry.TryGetRegistration(
                    new TypedService(typeof(IAuthUserManager)), out var registration))
            {
                // Get the concrete type (implementation) for the IAuthUserManager service
                var concreteType = registration.Activator.LimitType;

                // Assert or check if the type is the expected one
                Console.WriteLine($"Concrete type: {concreteType.FullName}");
                // Add assertions if needed
                Assert.NotNull(concreteType);
            }

            //var service = new TypedService(typeof(IAuthUserManager));
            //var re = _fixture.Container.ResolveOptionalService(service);

            //if (re != null)
            //{
            //    // Get the concrete type of the implementation
            //    var concreteType = componentRegistration.Activator.LimitType;
            //    Console.WriteLine($"Concrete type: {concreteType.FullName}");
            //    // Add assertions if needed
            //    Assert.NotNull(concreteType);
            //}
        }
    }
}
