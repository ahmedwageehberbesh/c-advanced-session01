using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Numerics;
using System.Text;

namespace Advanced01_ِAssignment
{
    internal static class Helper
    {
        public static void Swap<T>(ref T a, ref T b) 
        {
            T temp = a;
            a = b;
            b = temp;
            Console.WriteLine("Swapped");
        }

        public static T FindMax<T>(List<T> list) where T : IComparable<T> 
        {
            if (list == null || list.Count == 0)
            {
                throw new ArgumentException("List cannot be null or empty.", nameof(list));
            }
            T max = list[0];
            foreach (T item in list)
            {
                if (item.CompareTo(max) > 0)
                {
                    max = item;
                    Console.WriteLine(max);
                }
            }
            return max;
        }
        public static void SwapStruct<T>(ref T a, ref T b) where T : struct
        {
                T temp = a;
                a = b;
                b = temp;
                Console.WriteLine("Swapped");
              
        }
        public static T Sum<T>(T a, T b) where T : struct,INumber<T>
        {
            
            return a +b;
        }

       
    }
}
