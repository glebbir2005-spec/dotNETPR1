namespace dotNETPR1
{
    internal class Box
    {
        private const int capacity = 100;
        private int candiesСount = 0;
        private readonly Wrapper[] content = new Wrapper[capacity];

        public void AddCandy(Wrapper candy)
        {
            content[candiesСount] = candy;
            candiesСount++;
        }

        public float CalculateTotalCost()
        {
            float totalCost = 0;
            for (int i = 0; i < candiesСount; i++)
            {
                totalCost += content[i].Cost + content[i].Unpack().CalcCost();
            }
            return totalCost;
        }
    }
}
