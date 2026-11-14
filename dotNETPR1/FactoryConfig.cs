using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;

namespace dotNETPR1
{
    internal class FactoryConfig
    {
        public int CaramelCreateTime { get; private set; }
        public int CaramelPackTime { get; private set; }
        public float CaramelWrapperCost { get; private set; }
        public float CaramelFillingCost { get; private set; }

        public int ClassicCreateTime { get; private set; }
        public int ClassicPackTime { get; private set; }
        public float ClassicWrapperCost { get; private set; }
        public float ClassicFillingCost { get; private set; }
        public float ClassicGlazeCost { get; private set; }

        public static FactoryConfig Load(string filePath, Logger logger)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new CandyFactoryException("Путь к файлу конфигурации не задан", logger);
            }

            string[] lines = File.ReadAllLines(filePath);
            Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('=', 2);
                if (parts.Length != 2)
                {
                    throw new CandyFactoryException($"Некорректная строка конфигурации: {line}", logger);
                }

                values[parts[0].Trim()] = parts[1].Trim();
            }

            return new FactoryConfig
            {
                CaramelCreateTime = ParsePositiveInt(values, "CaramelCreateTime", logger),
                CaramelPackTime = ParsePositiveInt(values, "CaramelPackTime", logger),
                CaramelWrapperCost = ParseNonNegativeFloat(values, "CaramelWrapperCost", logger),
                CaramelFillingCost = ParseNonNegativeFloat(values, "CaramelFillingCost", logger),
                ClassicCreateTime = ParsePositiveInt(values, "ClassicCreateTime", logger),
                ClassicPackTime = ParsePositiveInt(values, "ClassicPackTime", logger),
                ClassicWrapperCost = ParseNonNegativeFloat(values, "ClassicWrapperCost", logger),
                ClassicFillingCost = ParseNonNegativeFloat(values, "ClassicFillingCost", logger),
                ClassicGlazeCost = ParseNonNegativeFloat(values, "ClassicGlazeCost", logger)
            };
        }

        private static int ParsePositiveInt(Dictionary<string, string> values, string key, Logger logger)
        {
            if (!values.TryGetValue(key, out string rawValue))
            {
                throw new CandyFactoryException($"В конфигурации отсутствует параметр {key}", logger);
            }

            int result = int.Parse(rawValue, CultureInfo.InvariantCulture);
            if (result <= 0)
            {
                throw new CandyFactoryException($"Значение параметра {key} должно быть больше 0", logger);
            }

            return result;
        }

        private static float ParseNonNegativeFloat(Dictionary<string, string> values, string key, Logger logger)
        {
            if (!values.TryGetValue(key, out string rawValue))
            {
                throw new CandyFactoryException($"В конфигурации отсутствует параметр {key}", logger);
            }

            float result = float.Parse(rawValue, CultureInfo.InvariantCulture);
            if (result < 0)
            {
                throw new CandyFactoryException($"Значение параметра {key} не может быть отрицательным", logger);
            }

            return result;
        }
    }
}
