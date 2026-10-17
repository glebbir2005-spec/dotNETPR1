using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dotNETPR1
{
    internal interface IConsumer<in T> where T : Candy
    {
        void Consume(T candy);
    }
}
