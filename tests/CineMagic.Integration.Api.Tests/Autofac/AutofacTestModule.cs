using Autofac;
using CineMagic.Api.Application.Managers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;


namespace CineMagic.Integration.Api.Tests.Autofac
{
    internal class AutofacTestModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {

            builder.Register(c => Mock.Of<IAuthUserManager>()).As<IAuthUserManager>();// to investigate
            builder.Register(c => Mock.Of<ILoggerFactory>()).As<ILoggerFactory>();
            builder.RegisterGeneric(typeof(Logger<>)).As(typeof(ILogger<>)).SingleInstance();
            builder.Register(c => CreateMockedConfiguration()).As<IConfiguration>();
            builder.Register(c => Mock.Of<IHttpContextAccessor>()).As<IHttpContextAccessor>();
        }

        private static IConfiguration CreateMockedConfiguration()
        {
            var configurationMock = new Mock<IConfiguration>();

            configurationMock.SetupGet(c => c["ConnectionStrings:root-user"])
                                .Returns("Host=localhost;Username=****;Password=****;Database=*****;");
            configurationMock.SetupGet(c => c["ConnectionStrings:read-write-user"])
                                .Returns("Host=localhost;Username=****;Password=****;Database=*****;");
            configurationMock.SetupGet(c => c["IdentityContextConfiguration:ConnectionString"])
                                .Returns("Host=localhost;Username=****;Password=****;Database=*****;");
            configurationMock.SetupGet(c => c["MassTransitConfiguration:Host"])
                                .Returns("host");
            configurationMock.SetupGet(c => c["MassTransitConfiguration:User"])
                                .Returns("user");
            configurationMock.SetupGet(c => c["MassTransitConfiguration:Password"])
                                .Returns("password");

            return configurationMock.Object;
        }
    }

}
