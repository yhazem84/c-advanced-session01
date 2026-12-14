using System;
using System.Collections.Generic;
using System.Text;

namespace CSAdvanced_01
{
    public interface IRepository<T>
    {
        public void Add(T item);
        public T Get();
    }
}
