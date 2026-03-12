using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.Constraint.MultipleConstraints
{
    internal class Employee : IComparable<Employee>
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int CompareTo(Employee? other) => Id.CompareTo(other.Id);
        public override string ToString() => $"{Id}:{Name}";
     
    }
}
