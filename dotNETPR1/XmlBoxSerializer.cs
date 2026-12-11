using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace dotNETPR1
{
    public class XmlBoxSerializer<T> : IBoxSerializer<T> where T : IBoxItem
    {
        private readonly Logger logger;

        public XmlBoxSerializer(Logger logger = null)
        {
            this.logger = logger;
        }

        public string FormatName => "XML";

        public void Serialize(Box<T> box, string filePath)
        {
            if (box == null)
            {
                throw new CandyFactoryException("Коллекция для сериализации не задана", logger);
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new CandyFactoryException("Путь к файлу для сериализации не задан", logger);
            }

            logger?.Log("Сериализация", $"Начало сериализации коллекции в формат {FormatName} (файл: {filePath})");

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(Box<T>));
                XmlWriterSettings settings = new XmlWriterSettings
                {
                    Indent = true,
                    Encoding = new UTF8Encoding(false)
                };

                using (XmlWriter writer = XmlWriter.Create(filePath, settings))
                {
                    serializer.Serialize(writer, box);
                }

                logger?.Log("Сериализация", $"Коллекция успешно сериализована в формат {FormatName} (элементов: {box.Count}, файл: {filePath})");
            }
            catch (InvalidOperationException ex)
            {
                throw new CandyFactoryException($"Ошибка сериализации в формат {FormatName}", ex, logger);
            }
        }

        public Box<T> Deserialize(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new CandyFactoryException("Путь к файлу для десериализации не задан", logger);
            }

            if (!File.Exists(filePath))
            {
                throw new CandyFactoryException($"Файл для десериализации не найден: {filePath}", logger);
            }

            logger?.Log("Десериализация", $"Начало десериализации коллекции из формата {FormatName} (файл: {filePath})");

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(Box<T>));
                using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    Box<T> result = (Box<T>)serializer.Deserialize(stream);
                    if (result == null)
                    {
                        throw new CandyFactoryException($"Не удалось десериализовать коллекцию из формата {FormatName}", logger);
                    }

                    logger?.Log("Десериализация", $"Коллекция успешно десериализована из формата {FormatName} (элементов: {result.Count}, файл: {filePath})");
                    return result;
                }
            }
            catch (InvalidOperationException ex)
            {
                throw new CandyFactoryException($"Ошибка десериализации из формата {FormatName}", ex, logger);
            }
        }
    }
}