using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dotNETPR1
{
    public class ClassicCandy : Candy
    {
        public Glaze Glaze { get; set; }

        public ClassicCandy()
        {
        }

        public ClassicCandy(Filling filling, Glaze glaze)
        {
            Filling = filling;
            Glaze = glaze;
        }

        public override void Eat()
        {
            Console.WriteLine("глазурь и шоколад");
        }

        public override float CalcCost()
        {
            return Filling.Cost + Glaze.Cost;
        }
    }
}
