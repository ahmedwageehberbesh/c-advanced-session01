using Advanced01_ِAssignment.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced01_ِAssignment
{
    internal class Repository<T> : IRepository<T> where T : BaseEntity 
    {
        private List<T> items = new List<T>();
        public T Item { get; set; } = default!;
        public void Add(T item)
        {
            items.Add(item);
            Console.WriteLine("Item added.");
        }
        public bool Contains(T item)
        {
            if (items.Contains(item))
                return true;

            return false;
        }
        public void Remove(T item)
        {
            if (!items.Contains(item))
            {
                Console.WriteLine("Item not found.");
                return;
            }
            items.Remove(item);
            Console.WriteLine("Item removed.");
        }

        public void DisplayAllItems()
        {
            Console.WriteLine("All Items:");
            foreach (var item in items)
            {
                Console.WriteLine(item);
            }
        }
    }
}
