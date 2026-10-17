using dotNETPR1;

ICandyFactory caramelFactory = new CaramelCandyFactory();
ICandyFactory classicFactory = new ClassicCandyFactory();

// обобщенная коллекция Box<T>
Box<Wrapper> box = new Box<Wrapper>();

Console.WriteLine("производство");

Console.WriteLine("изготавливаем карамельную конфету");
Candy caramelCandy = caramelFactory.CreateCandy();
Wrapper wrappedCaramel = caramelFactory.PackCandy(caramelCandy);
box.Add(wrappedCaramel); // метод ICollection.Add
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
Console.WriteLine($"конфет в коробке: {box.Count}"); // метод ICollection.Count
Console.WriteLine($"стоимость коробки: {box.CalculateTotalCost()}"); // работает через IEnumerable


// демонстрация обобщений
CaramelCandyFactory carFact = new CaramelCandyFactory();
IProducer<CaramelCandy> caramelProducer = carFact;
IProducer<Candy> generalProducer = caramelProducer;

Candy newCandy = generalProducer.Produce();

IConsumer<Candy> person = new Person();
IConsumer<CaramelCandy> caramelConsumer = person;

caramelConsumer.Consume((CaramelCandy)newCandy);

Console.ReadLine();