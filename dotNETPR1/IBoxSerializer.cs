using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dotNETPR1
{
    public interface IBoxSerializer<T> where T : IBoxItem
    {
        string FormatName { get; }
        void Serialize(Box<T> box, string filePath);
        Box<T> Deserialize(string filePath);
    }
}
