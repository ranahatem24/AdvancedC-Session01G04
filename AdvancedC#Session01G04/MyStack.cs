using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04
{
    public class MyStack<T>
    {
        private T[] _items;
        private int _top;
        public int Count => _top;

        public MyStack(int Capacity)
        {
            _items = new T[Capacity];
            _top = 0;
        }
         public void Push(T item)
        {
       if(_top<_items.Length)
            {
                _items[_top++] = item;
            }
        }

         public T Pop()
        {
if(_top>0)
            {
                return _items[--_top];
            }
            return default;
        }
        public T Peek()
        {
if(_top>0)
            {
                return _items[_top - 1];
            }
            return default;
        }
    }
}
