using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.Constraint.New__
{
    internal class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Person()
        {
            Name = "Rana";
            Age = 30;

            
        }
        public override string ToString() => $" Name:{Name}::Age:{Age}";
      
    }
}
