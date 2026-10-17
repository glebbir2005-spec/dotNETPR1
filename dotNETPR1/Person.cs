using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dotNETPR1
{
    internal class Person : IConsumer<Candy>
    {
        public void Consume(Candy candy)
        {
            Console.Write("Человек ест конфету: ");
            candy.Eat();
        }
    }
}
