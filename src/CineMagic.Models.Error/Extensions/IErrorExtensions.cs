using FluentResults;

namespace CineMagic.Models.Error.Extensions
{
    public static class IErrorExtensions
    {
        public static CinerrorCode GetErrorCode(this IError error)
        {
            if (!error.Metadata.TryGetValue(Cinerror.CinerrorCodeKey, out var objectCinerrorCode))
            {
                throw new InvalidOperationException($"Can not find '{nameof(CinerrorCode)}' in metadata.");
            }

            if(objectCinerrorCode is not CinerrorCode cinerrorCode)
            {
                throw new InvalidOperationException($"Object stored in error metadata is not '{nameof(CinerrorCode)}'.");
            }
            
            return cinerrorCode;
        }
    }
}
