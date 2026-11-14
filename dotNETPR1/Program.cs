using dotNETPR1;
using System;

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

    logger.Log("Производство", "Изготавливаем карамельную конфету");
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

    logger.Log("Операция", "Сортировка коллекции");
    Func<Wrapper, Wrapper, int> sortByCostDescending = (x, y) => y.GetTotalCost().CompareTo(x.GetTotalCost());
    box.Sort(sortByCostDescending);

    logger.Log("Операция", "Вывод отсортированного содержимого коробки");
    Action<Wrapper> printWrapperInfo = w =>
    {
        string candyType = w.Unpack().GetType().Name;
        logger.Log("Элемент коробки", $"Тип: {candyType}, Итоговая стоимость: {w.GetTotalCost()}");
    };
    box.ForEach(printWrapperInfo);

    logger.Log("Завершение", "Программа выполнена");
}
catch (CandyFactoryException ex)
{
    Console.WriteLine($"Обработка пользовательского исключения: {ex.Message}");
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