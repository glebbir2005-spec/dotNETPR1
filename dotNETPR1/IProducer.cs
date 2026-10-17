using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dotNETPR1
{
    internal interface IProducer<out T> where T : Candy
    {
        T Produce();
    }
}
