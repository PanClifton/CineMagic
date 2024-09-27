namespace CineMagic.Common.StrongTypes.Tests
{
    public class EmailTests
    {
        [Theory]
        [InlineData("test@gmail.com")]
        [InlineData("test.test@gmail.com")]
        [InlineData("test.test43@gmail.com")]
        public void Create_WhenCalled_ShouldCreate(string email)
        {
            // arrange
            var result = Email.Create(email);

            // assert
            result.Value.Should().Be(email);    
        }


    }
}
