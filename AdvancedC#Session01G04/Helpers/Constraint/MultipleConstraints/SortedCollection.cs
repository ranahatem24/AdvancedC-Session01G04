using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.Constraint.MultipleConstraints
{
    internal class SortedCollection<T> where T:class,IComparable<T>,new()
    {
        private List<T> _items = new List<T>();
        public void Add(T item) => _items.Add(item);
        public IEnumerable<T>GetSorted()
        {
            _items.Sort();
            return _items;
        }
        public T CreateNew() => new T();
    }
}
