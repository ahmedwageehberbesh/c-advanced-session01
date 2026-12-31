using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced01_ِAssignment
{
    internal class MyClass<T> where T: new()
    {
        public T Create()
        {
            return new T();

        }
    }
}
