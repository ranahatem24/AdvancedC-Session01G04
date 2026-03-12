using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.Constraint.Struct
{
    internal class ValueContainer<T> where T:struct
    {
        public ValueContainer(T value)
        {
            Value = value;
        }

        public T Value { get; set; }
    }
}
