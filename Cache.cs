using System;
using System.Collections.Generic;
using System.Text;

namespace CSAdvanced_01
{
    public class Cache<T> : IRepository<T>
    {
        public T Value { get; set; }

        public void Add(T item)
        {
            Value = item;
        }

        public T Get()
        {
            return Value;
        }

        public void Remove()
        {
            Value = default(T);
        }

        public void Contains(T item)
        {
            if (Value.Equals(item))
            {
                Console.WriteLine("Item exists in the cache.");
            }
            else
            {
                Console.WriteLine("Item does not exist in the cache.");
            }
        }

        public void ExpirationSupport(TimeOnly expirationTime)
        {
            Console.WriteLine($"Cache item will expire in {expirationTime}");
        }

    }
}
