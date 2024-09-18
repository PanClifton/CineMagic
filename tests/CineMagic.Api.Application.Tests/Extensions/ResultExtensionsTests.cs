using CineMagic.Api.Application.Extensions;
using FluentResults;

namespace CineMagic.Api.Application.Tests.Extensions
{
    public class ResultExtensionsTests
    {
        [Fact]
        public void Test()
        {     
            Result.Ok("hello").ToActionResult();
            Result.Fail<string>("hello").ToActionResult();
        }
    }   
}
