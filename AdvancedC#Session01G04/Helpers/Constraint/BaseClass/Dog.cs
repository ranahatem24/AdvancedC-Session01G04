using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.Constraint.BaseClass
{
    internal class Dog:Animal
    {
        public Dog()
        {
            Name = "Dog";
        }
        public Dog( string name)
        {
            Name = name; 
        }
        public override string Speak() => "Woof!";
       
    }
}
