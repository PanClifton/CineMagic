using CineMagic.Api.Application.Extensions;
using CineMagic.Models.Error.Models;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CineMagic.Api.Application.Tests.Extensions
{
    public class ResultExtensionsTests
    {
        [Theory]
        [MemberData(nameof(ToActionResultTestData), MemberType = typeof(ResultExtensionsTests))]
        public void ToActionResult_WhenCalled_OnFail_ShouldReturnExpected(Result<string> subjectUnderTest, BadRequestObjectResult expectedResult)
        {
            // act
            var actualResult = subjectUnderTest.ToActionResult();
            
            // assert
            actualResult.Should().BeEquivalentTo(expectedResult);
        }

        [Fact]
        public void ToActionResult_WhenCalled_OnUnit_ShouldReturnExpected()
        {
            // act
            var result = Result.Ok(Unit.Value).ToActionResult();

            // assert
            result.Should().BeEquivalentTo(new NoContentResult());
        }

        [Fact]
        public void ToActionResult_WhenCalled_OnSuccess_ShouldReturnExpected()
        {
            // act
            var result = Result.Ok("hello !!!").ToActionResult();

            // assert
            result.Should().BeEquivalentTo(new OkObjectResult("hello !!!"));
        }

        public static TheoryData<Result<string>, BadRequestObjectResult> ToActionResultTestData()
        {
            return new TheoryData<Result<string>, BadRequestObjectResult>()
            {
                { 
                    Result.Fail("fail"),
                    new BadRequestObjectResult(ApiErrorResponseBody.Create("fail"))
                },
            };
        }
    }
}
