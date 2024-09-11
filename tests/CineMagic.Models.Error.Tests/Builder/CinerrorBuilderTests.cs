using CineMagic.Models.Error.Builder;
using FluentResults;

namespace CineMagic.Models.Error.Tests.Builder
{
    public class CinerrorBuilderTests
    {
        [Fact]
        public void Build_WhenCalled_ShouldBuild()
        {
            // act
            var result = new CinerrorBuilder()
                .WithErrorMessage(_expectedMessage)
                .WithCinerrorCode(CinerrorCode.None)
                .Build();

            // assert
            result.Message.Should().Be(_expectedMessage);
            result.Metadata.Should().BeEquivalentTo(_metadata);
        }

        private static string _expectedMessage = "jeffrey tubes blocked.";

        private readonly Dictionary<string, object> _metadata = new Dictionary<string, object>()
            {
                { Cinerror.CinerrorCodeKey, CinerrorCode.None }
            };
    }
}
