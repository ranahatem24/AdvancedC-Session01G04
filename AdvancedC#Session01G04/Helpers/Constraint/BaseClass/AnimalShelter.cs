using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.Constraint.BaseClass
{
    internal class AnimalShelter<T> where T:Animal
    {
        private List<T> _animals = new List<T>();
        public void Add(T animal) => _animals.Add(animal);
        public void MakeAllSpeak()
        {
            foreach (T animal in _animals)
            {
                Console.WriteLine($"{animal.Name}:{animal.Speak()}"); 
            }
        }
    }
}
