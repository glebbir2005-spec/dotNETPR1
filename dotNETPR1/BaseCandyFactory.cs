using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dotNETPR1
{
    internal abstract class BaseCandyFactory : ICandyFactory
    {
        public int WorkTime { get; private set; }

        protected abstract int CreateTime { get; }
        protected abstract int PackTime { get; }
        protected abstract float WrapperCost { get; }

        public Candy CreateCandy()
        {
            WorkTime += CreateTime;
            return CreateSpecificCandy();
        }

        protected abstract Candy CreateSpecificCandy();

        public Wrapper PackCandy(Candy candy)
        {
            WorkTime += PackTime;
            return new Wrapper(candy, WrapperCost);
        }
    }
}
