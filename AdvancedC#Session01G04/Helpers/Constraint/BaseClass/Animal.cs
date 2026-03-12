using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.Constraint.BaseClass
{
    internal class Animal

    {
        public string Name { get; set; }
        public virtual string Speak()
        {
            return "MakeSound";
        }
    }
}
