using Autofac;
using Autofac.Core;
using CineMagic.Api.Application.Managers;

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
    }
}
