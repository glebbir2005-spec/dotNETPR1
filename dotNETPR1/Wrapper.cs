namespace dotNETPR1
{
    internal class Wrapper : IBoxItem
    {
        public float Cost { get; }
        private Candy candy;

        public Wrapper(Candy candy, float cost) 
        { 
            this.candy = candy;
            Cost = cost;
        }

        public Candy Unpack()
        {
            return candy;
        }

        public float GetTotalCost() 
        {
            return Cost + candy.CalcCost();
        }
    }
}
