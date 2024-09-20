using CineMagic.Models.Error.Models;
using FluentResults;

namespace CineMagic.Models.Error.Extensions
{
    public static class ResultExtensions
    {
        public static Result WithErrorCode(this Result result, CinerrorCode code)
        {
            if (!result.IsFailed)
            {
                throw new InvalidOperationException($"Can not add '{nameof(CinerrorCode)}' to succesfull result.");
            }

            if (!result.Errors[0].Metadata.TryAdd(Cinerror.CinerrorCodeKey, code))
            {
                throw new InvalidOperationException($"Error code already added to 'Metadata'.");
            }

            return result;
        }

        public static CinerrorCode GetErrorCode<TValue>(this Result<TValue> result)
        {
            if (!result.IsFailed)
            {
                throw new InvalidOperationException($"Can not get '{nameof(CinerrorCode)}' from succesfull result.");
            }

            return result.Errors[0].GetErrorCode();
        }

        public static ApiErrorResponseBody ToApiErrorResponseBody<TValue>(this Result<TValue> result)
        {
            if (!result.IsFailed)
            {
                throw new InvalidOperationException($"Succesfull result can not be parsed to '{nameof(ApiErrorResponseBody)}'.");
            }
            
            return ApiErrorResponseBody.Create(result.Errors.Select(e => e.Message).ToArray());
        }
    }
}
