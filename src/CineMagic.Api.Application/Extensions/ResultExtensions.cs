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

            if (result.ValueOrDefault is Unit)
            {
                return new NoContentResult();
            }

            return new OkObjectResult(result.ValueOrDefault);        
        }
    }
}
