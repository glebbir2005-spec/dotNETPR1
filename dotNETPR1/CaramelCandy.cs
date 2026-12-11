using System;

namespace dotNETPR1
{
    public class CaramelCandy : Candy
    {
        public CaramelCandy()
        {
        }

        public CaramelCandy(Filling filling)
        {
            Filling = filling;
        }

        public override void Eat()
        {
            Console.WriteLine("карамель");
        }

        public override float CalcCost()
        {
            return Filling.Cost;
        }
    }
}
