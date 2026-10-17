namespace dotNETPR1
{
    internal class CaramelCandy: Candy
    {
        public CaramelCandy(Filling filling) { Filling = filling; }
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
