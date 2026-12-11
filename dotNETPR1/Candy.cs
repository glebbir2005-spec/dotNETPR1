using System.Xml.Serialization;

namespace dotNETPR1
{
    [XmlInclude(typeof(CaramelCandy))]
    [XmlInclude(typeof(ClassicCandy))]
    public abstract class Candy
    {
        public Filling Filling { get; set; }

        public abstract void Eat();
        public abstract float CalcCost();
    }
}