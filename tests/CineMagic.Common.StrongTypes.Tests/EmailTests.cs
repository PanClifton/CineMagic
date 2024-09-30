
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
        [MemberData(nameof(EqualsTestData), MemberType = typeof(EmailTests))]
        public void Equal_WhenCalled_ShouldReturnExpected(Email first, Email second, bool expectedResult)
        {
            // assert
            (first == second).Should().Be(expectedResult);
        }

        public static TheoryData<Email, Email, bool> EqualsTestData()
        {
            return new TheoryData<Email, Email, bool>()
            {
                {
                    Email.CreateNew("bc@wp.pl"),
                    Email.CreateNew("bc@wp.pl"),
                    true
                },
                {
                    Email.CreateNew("bc@wp.pl"),
                    Email.CreateNew("b_c@wp.pl"),
                    false
                },
            };
        }
    }
}
