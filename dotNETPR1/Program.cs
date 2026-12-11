using dotNETPR1;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

Logger logger = new Logger();
LogDestinations logTargets = new LogDestinations("execution_log.txt");

logger.LogEvent += logTargets.WriteToConsole;
logger.LogEvent += logTargets.WriteToFile;

try
{
    logger.Log("Инициализация", "Запуск фабрик");
    FactoryConfig config = FactoryConfig.Load("config.txt", logger);
    ICandyFactory caramelFactory = new CaramelCandyFactory(config);
    ICandyFactory classicFactory = new ClassicCandyFactory(config);
    Box<Wrapper> box = new Box<Wrapper>();

    logger.Log("Производство", "Изготавливаем первую карамельную конфету");
    Candy caramelCandy = caramelFactory.CreateCandy();
    Wrapper wrappedCaramel = caramelFactory.PackCandy(caramelCandy);
    box.Add(wrappedCaramel);
    logger.Log("Добавление", wrappedCaramel.GetTotalCost());

    logger.Log("Производство", "Изготавливаем первую классическую конфету");
    Candy classicCandy = classicFactory.CreateCandy();
    Wrapper wrappedClassic = classicFactory.PackCandy(classicCandy);
    box.Add(wrappedClassic);
    logger.Log("Добавление", wrappedClassic.GetTotalCost());

    logger.Log("Производство", "Изготавливаем вторую классическую конфету");
    Candy classicCandy2 = classicFactory.CreateCandy();
    Wrapper wrappedClassic2 = classicFactory.PackCandy(classicCandy2);
    box.Add(wrappedClassic2);
    logger.Log("Добавление", wrappedClassic2.GetTotalCost());

    logger.Log("Производство", "Изготавливаем вторую карамельную конфету");
    Candy caramelCandy2 = caramelFactory.CreateCandy();
    Wrapper wrappedCaramel2 = caramelFactory.PackCandy(caramelCandy2);
    box.Add(wrappedCaramel2);
    logger.Log("Добавление", wrappedCaramel2.GetTotalCost());

    logger.Log("Производство", "Изготавливаем третью классическую конфету");
    Candy classicCandy3 = classicFactory.CreateCandy();
    Wrapper wrappedClassic3 = classicFactory.PackCandy(classicCandy3);
    box.Add(wrappedClassic3);
    logger.Log("Добавление", wrappedClassic3.GetTotalCost());

    logger.Log("Производство", "Изготавливаем третью карамельную конфету");
    Candy caramelCandy3 = caramelFactory.CreateCandy();
    Wrapper wrappedCaramel3 = caramelFactory.PackCandy(caramelCandy3);
    box.Add(wrappedCaramel3);
    logger.Log("Добавление", wrappedCaramel3.GetTotalCost());

    logger.Log("Производство", "Изготавливаем четвертую классическую конфету");
    Candy classicCandy4 = classicFactory.CreateCandy();
    Wrapper wrappedClassic4 = classicFactory.PackCandy(classicCandy4);
    box.Add(wrappedClassic4);
    logger.Log("Добавление", wrappedClassic4.GetTotalCost());

    logger.Log("Дегустация", "Поедание конфет");
    wrappedCaramel.Unpack().Eat();
    wrappedClassic.Unpack().Eat();

    logger.Log("Статистика", $"Время работы карамельной фабрики: {caramelFactory.WorkTime}");
    logger.Log("Статистика", $"Время работы классической фабрики: {classicFactory.WorkTime}");
    logger.Log("Статистика", $"Конфет в коробке: {box.Count}");
    logger.Log("Статистика", $"Стоимость коробки: {box.CalculateTotalCost()}");

    if (box.Count < 2)
    {
        throw new CandyFactoryException("В коробке недостаточно элементов для сравнения", logger);
    }

    logger.Log("Операция", "Сравнение первых двух элементов коробки");
    ItemComparer<Wrapper> compareByCost = (x, y) => x.GetTotalCost().CompareTo(y.GetTotalCost());
    int comparisonResult = box.Compare(0, 1, compareByCost);
    logger.Log("Результат сравнения", comparisonResult);

    logger.Log("Операция", $"Запуск асинхронной сортировки коллекции (Главный поток ID {Thread.CurrentThread.ManagedThreadId})");
    Func<Wrapper, Wrapper, int> sortByCostDescending = (x, y) => y.GetTotalCost().CompareTo(x.GetTotalCost());
    Task sortTask = box.SortAsync(sortByCostDescending, logger, 200);

    logger.Log("Главный поток", $"Основной поток (ID {Thread.CurrentThread.ManagedThreadId}) не заблокирован и ожидает завершения сортировки");
    await sortTask;

    logger.Log("Операция", "Вывод отсортированного содержимого коробки");
    Action<Wrapper> printWrapperInfo = w =>
    {
        string candyType = w.Unpack().GetType().Name;
        logger.Log("Элемент коробки", $"Тип: {candyType}, Итоговая стоимость: {w.GetTotalCost()}");
    };
    box.ForEach(printWrapperInfo);

    IBoxSerializer<Wrapper>[] serializers =
    {
        new JsonBoxSerializer<Wrapper>(logger),
        new XmlBoxSerializer<Wrapper>(logger)
    };

    foreach (IBoxSerializer<Wrapper> serializer in serializers)
    {
        string filePath = $"box.{serializer.FormatName.ToLowerInvariant()}";
        logger.Log("Сериализация", $"Работа через единый интерфейс IBoxSerializer<Wrapper> с форматом {serializer.FormatName}");

        try
        {
            serializer.Serialize(box, filePath);
            Box<Wrapper> deserializedBox = serializer.Deserialize(filePath);

            logger.Log("Проверка десериализации", $"Формат: {serializer.FormatName}, конфет в восстановленной коробке: {deserializedBox.Count}, общая стоимость: {deserializedBox.CalculateTotalCost()}");
            deserializedBox.ForEach(printWrapperInfo);
        }
        catch (NotImplementedException ex)
        {
            logger.Log("Заглушка", ex.Message);
        }
    }

    logger.Log("Завершение", "Программа выполнена");
}
catch (CandyFactoryException ex)
{
    Console.WriteLine($"исключение: {ex.Message}");
}
catch (IOException ex)
{
    logger.LogEvent -= logTargets.WriteToFile;
    logger.Log("Ошибка ввода-вывода", ex.Message);
}
catch (FormatException ex)
{
    logger.Log("Ошибка формата конфигурации", ex.Message);
}