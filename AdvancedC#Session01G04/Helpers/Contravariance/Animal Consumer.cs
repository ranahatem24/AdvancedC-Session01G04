using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdvancedC_Session01G04.Helpers.Constraint.BaseClass;

namespace AdvancedC_Session01G04.Helpers.Contravariance
{
    internal class Animal_Consumer : IConsumer<Animal>
    {
        public void Consume(Animal animal)
        {
            Console.WriteLine($"Consuming:{animal.Name}-{animal.Speak()}");
        }
       
    }
}
