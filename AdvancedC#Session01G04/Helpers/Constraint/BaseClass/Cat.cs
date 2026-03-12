using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.Constraint.BaseClass
{
    internal class Cat:Animal
    {
        public Cat()
        {
            Name = "Cat01";
        }
        public Cat(string name)
        {
            Name = name;
        }
        public override string Speak() => "Meao!";
    }
}
