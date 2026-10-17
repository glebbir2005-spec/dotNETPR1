namespace dotNETPR1
{
    internal abstract class Candy
    {
        protected Filling Filling { get; set; }

        public abstract void Eat();
        public abstract float CalcCost();
    }
}
