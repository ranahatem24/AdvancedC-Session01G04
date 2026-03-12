using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_Session01G04.Helpers.Contravariance
{
    internal interface IConsumer<in T>
    {
        void Consume(T item);
    }
}
