namespace CineMagic.Common.StrongTypes
{
    public sealed class DateOfBirth
    {
        public DateTime Value { get; }

        private DateOfBirth(DateTime value)
        {
            Value = value;
        }

        public static DateOfBirth CreateNew(DateTime value)
        {
            return new DateOfBirth(value);
        }

        public int GetAge()
        {
            return DateTime.UtcNow.Year - Value.Year;
        }

        public static implicit operator DateOfBirth(DateTime value)
        {
            return CreateNew(value);
        }
    }
}
