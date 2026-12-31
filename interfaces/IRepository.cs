using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Advanced01_ِAssignment.interfaces
{
    internal interface IRepository<T> where T : class
    {
        public T Item { get; set; }

        public void Add(T item);
        public void Remove(T item);
        public bool Contains(T item);
        
    }
}
