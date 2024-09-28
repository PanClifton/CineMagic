using Autofac;
using CineMagic.Api.Application.Validators;
using CineMagic.Common.Utils.Factory;

namespace CineMagic.Integration.Api.Tests.Autofac
{
    public class AutofacRegistrationsTests : IClassFixture<AutofacRegistrationsTestFixture>
    {
        private readonly AutofacRegistrationsTestFixture _fixture;

        public AutofacRegistrationsTests(AutofacRegistrationsTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public void AutofacRegistrations()
        {
            var factory = _fixture.Container.Resolve<IFactory<Type, IApiRequestValidator>>();
        }
    }
}
