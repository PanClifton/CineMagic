using Autofac;
using CineMagic.Api.Application.Handlers.Rents.CreateRent;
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
        [MemberData(nameof(ApiValidatableRequestTestData), MemberType = typeof(AutofacRegistrationsTests))]
        public void ValidatatorsShouldBeRegisteredForAllValitatableRequests(Type type)
        {
            // act
            Action act = () => _fixture.RequestValidatorFactory.Build(type);

            // assert
            act.Should().NotThrow<InvalidOperationException>();
        }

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
    }
}
