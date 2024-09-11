using FluentResults;
using CineMagic.Models.Error.Extensions;

namespace CineMagic.Models.Error.Tests.Extensions
{
    public class ResultExtensionsTests
    {
        [Fact]
        public void WithErrorCode_WhenCalled_ShouldAddError()
        {
            // act
            var result = Result.Fail("eroro").WithErrorCode(CinerrorCode.NotFound);

            // assert
            result.Errors[0].Metadata.Should().BeEquivalentTo(_metadata);
        }

        [Fact]
        public void WithErrorCode_WhenCalled_OnSucces_ShouldThrow()
        {
            // act
            Action act = () => Result.Ok().WithErrorCode(CinerrorCode.NotFound);

            // assert
            var exception = act.Should().Throw<InvalidOperationException>();
            exception.WithMessage("Can not add 'CinerrorCode' to succesfull result.");
        }

        [Fact]
        public void WithErrorCode_WhenCalled_OnErrorCodeAlreadyAdded_ShouldThrow()
        {
            // arrange
            var result = Result.Fail("error").WithErrorCode(CinerrorCode.NotFound);
         
            // act
            Action act = () => result.WithErrorCode(CinerrorCode.NotFound);

            // assert
            var exception = act.Should().Throw<InvalidOperationException>();
            exception.WithMessage("Error code already added to 'Metadata'.");
        }

        private readonly Dictionary<string, object> _metadata = new Dictionary<string, object>()
            {
                { Cinerror.CinerrorCodeKey, CinerrorCode.NotFound }
            };
    }
}
