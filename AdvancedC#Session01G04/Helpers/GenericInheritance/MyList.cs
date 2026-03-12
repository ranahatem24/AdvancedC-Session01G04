using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.GenericInheritance
{
    internal class MyList<T>
    {
        protected List<T> _items = new List<T>();
        public void Add(T item) => _items.Add(item);
        public int Count => _items.Count;
    }
}
