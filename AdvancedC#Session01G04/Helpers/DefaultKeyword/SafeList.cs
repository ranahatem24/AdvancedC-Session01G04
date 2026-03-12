using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.DefaultKeyword
{
    internal class SafeList<T>
    {
        private List<T> _items = new List<T>();
        public void Add(T item) => _items.Add(item);
        public T GetAt(int index)
        {
            if(index>=0 &&index<_items.Count)
            {
                return _items[index];
            }
            return default(T);
        }
    }
}
