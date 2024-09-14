using FluentResults;
using MediatR;

namespace CineMagic.Common.StrongTypes
{
    public sealed class UnitResult : Result
    {
        private UnitResult() { }

        public static Result<Unit> Instance => Unit.Value;
    }
}
