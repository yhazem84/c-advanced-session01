using System;
using System.Collections.Generic;
using System.Text;

namespace CSAdvanced_01
{
    public class Container<T> 
    {
        public T Value { get; set; }
        public void Add (T item)
        {
            Value = item;
        }
        public T Get()
        {
            return Value;
        }
    }
}
