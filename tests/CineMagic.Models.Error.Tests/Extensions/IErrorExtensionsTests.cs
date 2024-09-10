using CineMagic.Models.Error.Builder;
using CineMagic.Models.Error.Extensions;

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
    }
}
