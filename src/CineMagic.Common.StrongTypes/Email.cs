using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace CineMagic.Common.StrongTypes
{
    public class Email : IEqualityComparer<Email>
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

        public bool Equals(Email? x, Email? y)
        {
            return x?.Value == y?.Value;
        }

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
