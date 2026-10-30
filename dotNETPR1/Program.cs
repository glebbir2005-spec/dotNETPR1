using dotNETPR1;

ICandyFactory caramelFactory = new CaramelCandyFactory();
ICandyFactory classicFactory = new ClassicCandyFactory();

Box<Wrapper> box = new Box<Wrapper>();

Console.WriteLine("производство");

Console.WriteLine("изготавливаем карамельную конфету");
Candy caramelCandy = caramelFactory.CreateCandy();
Wrapper wrappedCaramel = caramelFactory.PackCandy(caramelCandy);
box.Add(wrappedCaramel);
Console.WriteLine("карамельная конфета создана, упакована и добавлена в коробку");

Console.WriteLine("\nизготавливаем классическую конфету");
Candy classicCandy = classicFactory.CreateCandy();
Wrapper wrappedClassic = classicFactory.PackCandy(classicCandy);
box.Add(wrappedClassic);
Console.WriteLine("классическая конфета создана, упакована и добавлена в коробку.");

Console.WriteLine("\nизготавливаем еще одну классическую конфету...");
Candy classicCandy2 = classicFactory.CreateCandy();
Wrapper wrappedClassic2 = classicFactory.PackCandy(classicCandy2);
box.Add(wrappedClassic2);
Console.WriteLine("вторая классическая конфета создана, упакована и добавлена в коробку.");

Console.WriteLine("\nдегустация");
Console.Write("ем конфету 1: ");
wrappedCaramel.Unpack().Eat();
Console.Write("ем конфету 2: ");
wrappedClassic.Unpack().Eat();

Console.WriteLine("\nстатистика");
Console.WriteLine($"время работы карамельной фабрики: {caramelFactory.WorkTime}");
Console.WriteLine($"время работы классической фабрики: {classicFactory.WorkTime}");

Console.WriteLine($"конфет в коробке: {box.Count}");
Console.WriteLine($"стоимость коробки: {box.CalculateTotalCost()}");


Console.WriteLine("\nработа с делегатами Func и Action ---");

Func<Wrapper, Wrapper, int> sortByCostDescending = (x, y) => y.GetTotalCost().CompareTo(x.GetTotalCost());

box.Sort(sortByCostDescending);

Console.WriteLine("содержимое коробки после сортировки по убыванию цены:");

Action<Wrapper> printWrapperInfo = w =>
{
    string candyType = w.Unpack().GetType().Name;
    Console.WriteLine($"тип: {candyType}, итоговая стоимость: {w.GetTotalCost()}");
};

box.ForEach(printWrapperInfo);


Console.WriteLine("\nдемонстрация обобщений");
CaramelCandyFactory carFact = new CaramelCandyFactory();
IProducer<CaramelCandy> caramelProducer = carFact;
IProducer<Candy> generalProducer = caramelProducer;

CaramelCandy caramelCandy2 = caramelProducer.Produce();
Candy cc = caramelCandy2;

Candy newCandy = generalProducer.Produce();

IConsumer<Candy> person = new Person();
IConsumer<CaramelCandy> caramelConsumer = person;

person.Consume(caramelCandy2);
caramelConsumer.Consume(caramelCandy2);
person.Consume(newCandy);

Console.ReadLine();