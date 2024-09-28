namespace CineMagic.Common.StrongTypes.Extensions
{
    public static class StringExtensions
    {
        public static Email ToEmail(this string? value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value)); 
            }

            return Email.Create(value);
        }
    }
}
