using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.MultipleTypeParameters
{
    internal class Triple<T1,T2,T3>
    {
        public Triple(T1 first, T2 second, T3 third)
        {
            First = first;
            Second = second;
            Third = third;
        }

        public T1 First { get; set; }
        public T2 Second { get; set; }
        public T3 Third { get; set; }
        public override string ToString() => $"{First}:{Second}:{Third}";
       
    }
}
