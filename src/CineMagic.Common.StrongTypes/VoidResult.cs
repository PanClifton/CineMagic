using FluentResults;
using MediatR;

namespace CineMagic.Common.StrongTypes
{
    public sealed class VoidResult : Result
    {
        private VoidResult() { }

        public static Result<Unit> Instance => Unit.Value;
    }
}
