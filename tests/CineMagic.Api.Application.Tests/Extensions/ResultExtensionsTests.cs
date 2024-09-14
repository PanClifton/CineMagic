using FluentResults;
using CineMagic.Api.Application.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CineMagic.Api.Application.Tests.Extensions
{
    public class ResultExtensionsTests
    {
        [Fact]
        public void Test()
        {
            VoidResult.Instance.ToActionResult();
        }

    }

    public sealed class VoidResult : Result
    {
        private VoidResult() { }

        public static Result<Unit> Instance => Unit.Value;
    }
}
