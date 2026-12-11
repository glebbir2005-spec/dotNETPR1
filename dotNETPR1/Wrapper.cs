namespace dotNETPR1
{
    public class Wrapper : IBoxItem
    {
        public float Cost { get; set; }
        public Candy Candy { get; set; }

        public Wrapper()
        {
        }

        public Wrapper(Candy candy, float cost)
        {
            Candy = candy;
            Cost = cost;
        }

        public Candy Unpack()
        {
            return Candy;
        }

        public float GetTotalCost()
        {
            return Cost + Candy.CalcCost();
        }
    }
}
