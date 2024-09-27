using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace CineMagic.Common.StrongTypes
{
    public class Email : IEqualityComparer<Email>
    {
        private static readonly Regex regex = new Regex("^[\\w-\\.]+@([\\w-]+\\.)+[\\w-]{2,4}$");

        public string Value { get; }

        public bool IsEmpty() => Value == string.Empty;

        private Email() { } // Required for EF Core to instantiate the object

        private Email(string value)
        {
            Value = value;
        }

        public static Email Create(string value)
        {
            if (!TryParse(value, out _))
            {
                throw new InvalidOperationException("Unable to create email from string.");
            }
            return new Email(value);
        }

        public static bool TryParse(string value, out Email email)
        {
            if (!regex.IsMatch(value))
            {
                email = new(string.Empty);
                return false;
            }
            email = new(value);
            return true;
        }

        public bool Equals(Email? first, Email? other)
        {
            return first?.Value == other?.Value;
        }

        public static bool operator ==(Email emailFirst, Email emailSecond) => emailFirst.Value == emailSecond.Value;

        public static bool operator !=(Email emailFirst, Email emailSecond) => emailFirst.Value == emailSecond.Value;


        public int GetHashCode([DisallowNull] Email obj)
        {
            return 1430287 * Value.GetHashCode();
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
