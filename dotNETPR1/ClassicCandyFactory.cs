namespace dotNETPR1
{
    internal class ClassicCandyFactory : BaseCandyFactory, IProducer<ClassicCandy>
    {
        private readonly FactoryConfig config;

        public ClassicCandyFactory(FactoryConfig config)
        {
            this.config = config;
        }
        protected override int CreateTime => config.ClassicCreateTime;
        protected override int PackTime => config.ClassicPackTime;
        protected override float WrapperCost => config.ClassicWrapperCost;

        protected override Candy CreateSpecificCandy()
        {
            Filling filling = new Filling(config.ClassicFillingCost);
            Glaze glaze = new Glaze(config.ClassicGlazeCost);
            return new ClassicCandy(filling, glaze);
        }

        public ClassicCandy Produce()
        {
            return (ClassicCandy)CreateCandy();
        }
    }
}