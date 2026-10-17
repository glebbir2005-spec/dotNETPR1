namespace dotNETPR1
{
    internal class ClassicCandyFactory : BaseCandyFactory, IProducer<ClassicCandy>
    {
        protected override int CreateTime => 8;
        protected override int PackTime => 20;
        protected override float WrapperCost => 2;

        protected override Candy CreateSpecificCandy()
        {
            Filling filling = new Filling(15);
            Glaze glaze = new Glaze(10);
            return new ClassicCandy(filling, glaze);
        }

        public ClassicCandy Produce()
        {
            return (ClassicCandy)CreateCandy();
        }
    }
}