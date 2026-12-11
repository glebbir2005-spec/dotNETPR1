using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dotNETPR1
{
    public class JsonBoxSerializer<T> : IBoxSerializer<T> where T : IBoxItem
    {
        private readonly Logger logger;

        public JsonBoxSerializer(Logger logger = null)
        {
            this.logger = logger;
        }

        public string FormatName => "JSON";

        public void Serialize(Box<T> box, string filePath)
        {
            logger?.Log("Сериализация", $"Попытка сериализации в формат {FormatName} (файл: {filePath}) — программная заглушка");
            throw new NotImplementedException("Сериализация в формат JSON пока не реализована.");
        }

        public Box<T> Deserialize(string filePath)
        {
            logger?.Log("Десериализация", $"Попытка десериализации из формата {FormatName} (файл: {filePath}) — программная заглушка");
            throw new NotImplementedException("Десериализация из формата JSON пока не реализована.");
        }
    }
}