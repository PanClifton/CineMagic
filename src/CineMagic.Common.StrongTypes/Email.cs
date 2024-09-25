namespace CineMagic.Common.StrongTypes
{
    public class Email
    {
        public string Value { get; }

        private Email() { } // Required for EF Core to instantiate the object

        private Email(string value)
        {
            Value = value;
        }

        public static Email Create(string value)
        {
            return new Email(value);
        }
    }
}
