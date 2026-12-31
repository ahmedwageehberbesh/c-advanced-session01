using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced01_ِAssignment
{
    internal class Container <T>
    {
        private List<T> items = new List<T>();
        public void Add(T item)
        {
            items.Add(item);
            Console.WriteLine($"Item added: {item}");
        }

        public T Get(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            
            return items[index];

        }
    }
}
