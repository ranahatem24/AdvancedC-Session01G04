using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.GenericInheritance
{
    internal class IntList:MyList<int>
    {
        public int Sum()
        {
            int Sum = 0;
            foreach (var item in _items)
            {
                Sum += item;
            }
            return Sum;
        }
    }
}
