using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced01_ِAssignment
{
    internal class SafeList<T>
    {
        private readonly List<T> items = new();
        public void Add(T item) => items.Add(item);
        public T? Get(int index) =>
            index >= 0 && index < items.Count ? items[index] : default;
    }
}
