 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.GenericMethods
{
    internal static class Utility
    {
        public static  void Swap<T>(ref T A, ref T B)
        {
            T temp = A;
            A = B;
            B = temp;
        }
        #region Max
        public static T FindMax<T>(T[]items) where T:IComparable<T>
        {
            T max = items[0];
            foreach ( T item in items)
            {
                if (item.CompareTo(max) > 0)
                    max = item;
            }
            return max;
        }
        #endregion
        #region Min
        public static T FindMin<T>(T[] items) where T : IComparable<T>
        {
            T min = items[0];
            foreach ( T item in items)
            {
                if (item.CompareTo(min) < 0)
                    min = item;
            }
            return min;
        }
        #endregion
        public static void PrintArray<T>(T[] items)
        {
            Console.WriteLine($"[{string.Join(",",items)}]");
        }
    }
}
