using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.StaticMembers
{
    internal class Counter01<T>
    {
        public static int Count { get; private set; } = 0;
        public static void Increment() => Count++;
        public static void Reset() => Count = 0;
    }
}
