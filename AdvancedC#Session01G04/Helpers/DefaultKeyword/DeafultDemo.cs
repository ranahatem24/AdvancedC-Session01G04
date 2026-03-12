using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.DefaultKeyword
{
    internal static class DeafultDemo
    {
        public static T GetDeafult<T>()
        {
            return default(T);
        }
    }
}
