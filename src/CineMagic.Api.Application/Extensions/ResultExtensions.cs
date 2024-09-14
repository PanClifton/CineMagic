using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CineMagic.Api.Application.Extensions
{
    internal static class ResultExtensions
    {
        internal static ActionResult ToActionResult<TValue>(this Result<TValue> result)
        {
            if (result.IsFailed)
            {
                return new BadRequestResult();
            }

            if (result.ValueOrDefault is not Unit)
            {
                return new OkObjectResult(result.ValueOrDefault);
            }

            return new NoContentResult();
        }
    }
}
