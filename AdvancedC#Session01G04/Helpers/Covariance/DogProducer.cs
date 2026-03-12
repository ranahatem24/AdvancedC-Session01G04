using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdvancedC_Session01G04.Helpers.Constraint.BaseClass;

namespace AdvancedC_Session01G04.Helpers.Covariance
{
    internal class DogProducer : IProducer<Dog>
    {
        public Dog Produce() => new Dog("Dog01");
       
    }
}
