namespace dotNETPR1
{
    internal class CaramelCandyFactory : BaseCandyFactory, IProducer<CaramelCandy>
    {
        private readonly FactoryConfig config;

        public CaramelCandyFactory(FactoryConfig config)
        {
            this.config = config;
        }

        protected override int CreateTime => config.CaramelCreateTime;
        protected override int PackTime => config.CaramelPackTime;
        protected override float WrapperCost => config.CaramelWrapperCost;
        protected override Candy CreateSpecificCandy()
        {
            Filling filling = new Filling(config.CaramelFillingCost);
            return new CaramelCandy(filling);
        }

        public CaramelCandy Produce()
        {
            return (CaramelCandy)CreateCandy();
        }
    }
}