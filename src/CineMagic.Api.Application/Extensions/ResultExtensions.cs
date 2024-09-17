using CineMagic.Common.StrongTypes;
using CineMagic.Models.Error.Extensions;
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
                var code = result.GetErrorCode();
                return new BadRequestObjectResult("");
            }

            if (result is Result<Unit>)
            {
                return new NoContentResult();
            }

            return new OkObjectResult(result.ValueOrDefault);        
        }
    }
}
