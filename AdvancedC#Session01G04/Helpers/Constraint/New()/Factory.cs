using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.Constraint.New__
{
    internal class Factory<T> where T:new ()
    {
        public T Create()
        {
            return new T();
        }
    }
}
