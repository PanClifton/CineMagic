using CineMagic.Api.Application.Extensions;
using CineMagic.Common.StrongTypes;
using FluentResults;
using MediatR;

namespace CineMagic.Api.Application.Tests.Extensions
{
    public class ResultExtensionsTests
    {
        [Fact]
        public void Test()
        {
            UnitResult.Instance.ToActionResult();
            Result.Ok("hello").ToActionResult();
            Result.Fail<string>("hello").ToActionResult();
        }
    }   
}
