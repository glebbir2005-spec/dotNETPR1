namespace dotNETPR1
{
    internal class CaramelCandyFactory : BaseCandyFactory, IProducer<CaramelCandy>
    {
        protected override int CreateTime => 10;
        protected override int PackTime => 10;
        protected override float WrapperCost => 1;

        protected override Candy CreateSpecificCandy()
        {
            Filling filling = new Filling(10);
            return new CaramelCandy(filling);
        }

        public CaramelCandy Produce()
        {
            return (CaramelCandy)CreateCandy();
        }
    }
}