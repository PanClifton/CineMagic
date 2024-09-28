using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMagic.Common.Utils.Factory
{
    public class Factory<TKey, TValue> : IFactory<TKey, TValue>
        where TValue : class
        where TKey : notnull
    {
        private readonly IDictionary<TKey, TValue> _registeredEntities;

        /// <summary>
        /// Initializes a new instance of the <see cref="Factory{TKey, TValue}"/> class.
        /// </summary>
        public Factory()
        {
            _registeredEntities = new ConcurrentDictionary<TKey, TValue>();
        }

        public void Register(TKey key, TValue value)
        {
            if (_registeredEntities.ContainsKey(key))
            {
                throw new InvalidOperationException($"The object for given key: '{key}' was already registered in factory.");
            }

            _registeredEntities.Add(key, value);
        }

        public TValue Build(TKey key)
        {
            if (!_registeredEntities.ContainsKey(key))
            {
                throw new InvalidOperationException($"Requested object was not registered for given '{key}'." +
                                                    $"Available registered objects are for the given types: '{string.Join(", ", _registeredEntities.Keys)}'.");
            }

            return _registeredEntities[key];
        }
    }
}
