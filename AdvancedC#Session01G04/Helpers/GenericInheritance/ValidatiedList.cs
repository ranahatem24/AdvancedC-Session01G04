using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.GenericInheritance
{
    internal class ValidatiedList<T>:MyList<T> where T:IComparable<T>
    {
        public T GetMin()
        {
            if (_items.Count == 0) return default;
            T min = _items[0];
            foreach (T item in _items)
            {
                if (item.CompareTo(min) < 0)
                    min = item;
            }
            return min;
        }
    }
}
