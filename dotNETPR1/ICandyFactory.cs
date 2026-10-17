namespace dotNETPR1
{
    internal interface ICandyFactory
    {
        int WorkTime { get; }
        Candy CreateCandy();
        Wrapper PackCandy(Candy candy);
    }
}
