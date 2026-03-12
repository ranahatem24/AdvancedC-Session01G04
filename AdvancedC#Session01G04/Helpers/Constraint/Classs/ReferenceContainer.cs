using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.Constraint.Classs
{
    internal class ReferenceContainer<T> where T:class
    {
        public ReferenceContainer(T value)
        {
            Value = value;
        }

        public T Value { get; set; }
    }
}
