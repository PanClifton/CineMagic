
namespace CineMagic.Common.StrongTypes.Tests
{
    public class EmailTests
    {
        [Theory]
        [InlineData("test@gmail.com")]
        [InlineData("test.test@gmail.com")]
        [InlineData("test.test43@gmail.com")]
        [InlineData("test.-test43@gmail.com")]
        public void Create_WhenCalled_ShouldCreate(string email)
        {
            // arrange
            var result = Email.CreateNew(email);

            // assert
            result.Value.Should().Be(email);
        }


        [Theory]
        [InlineData("bc@wp.pl", "bc@wp.pl", true)]
        [InlineData("bc@wp.pl", "b_c@wp.pl", false)]
        public void Equal_WhenCalled_ShouldReturnExpected(string first, string second, bool expectedResult)
        {
            // assert
            ((Email)first == (Email)second).Should().Be(expectedResult);
        }

        [Theory]
        [InlineData("bc@wp.pl", "bc@wp.pl", false)]
        [InlineData("bc@wp.pl", "b_c@wp.pl", true)]
        public void NotEqual_WhenCalled_ShouldReturnExpected(string first, string second, bool expectedResult)
        {
            // assert
            ((Email)first != (Email)second).Should().Be(expectedResult);
        }
    }
}
