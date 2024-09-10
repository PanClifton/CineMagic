using CineMagic.Models.Error.Builder;
using CineMagic.Models.Error.Extensions;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;

namespace CineMagic.Models.Error.Tests.Extensions
{
    public class IErrorExtensionsTests
    {
        [Fact]
        public void GetErrorCode_WhenCalled_ShouldReturnExpected()
        {
            // arrange
            var error = new CinerrorBuilder()
                        .WithCinerrorCode(CinerrorCode.None)
                        .Build();

            // act
            var result = error.GetErrorCode();

            // assert
            result.Should().Be(CinerrorCode.None);
        }


        [Fact]
        public void GetErrorCode_WhenCalled_OnCodeNotFound_ShouldThrow()
        {
            // arrange
            var error = new CinerrorBuilder().Build();

            // act
            Action act = () => error.GetErrorCode();

            // assert
            var excpetion = act.Should().Throw<InvalidOperationException>();
            excpetion.WithMessage("Can not find 'CinerrorCode' in metadata.");
        }

        [Fact]
        public void GetErrorCode_WhenCalled_OnUnexpectedObjectType_ShouldThrow()
        {
            // arrange
            var error = new Cinerror("eror", _metadata);       

            // act
            Action act = () => error.GetErrorCode();

            // assert
            var excpetion = act.Should().Throw<InvalidOperationException>();
            excpetion.WithMessage("Object stored in error metadata is not 'CinerrorCode'.");
        }

        private readonly Dictionary<string, object> _metadata = new Dictionary<string, object>()
            {
                { Cinerror.CinerrorCodeKey, "error" }
            };
    }

}
