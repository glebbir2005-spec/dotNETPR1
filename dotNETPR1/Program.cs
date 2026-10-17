using dotNETPR1;


ICandyFactory caramelFactory = new CaramelCandyFactory();
ICandyFactory classicFactory = new ClassicCandyFactory();

Box box = new Box();

Console.WriteLine("производство");

Console.WriteLine("изготавливаем карамельную конфету");
Candy caramelCandy = caramelFactory.CreateCandy();
Wrapper wrappedCaramel = caramelFactory.PackCandy(caramelCandy);
box.AddCandy(wrappedCaramel);
Console.WriteLine("карамельная конфета создана, упакована и добавлена в коробку");

Console.WriteLine("\nизготавливаем классическую конфету");
Candy classicCandy = classicFactory.CreateCandy();
Wrapper wrappedClassic = classicFactory.PackCandy(classicCandy);
box.AddCandy(wrappedClassic);
Console.WriteLine("классическая конфета создана, упакована и добавлена в коробку.");

Console.WriteLine("\nизготавливаем еще одну классическую конфету...");
Candy classicCandy2 = classicFactory.CreateCandy();
Wrapper wrappedClassic2 = classicFactory.PackCandy(classicCandy2);
box.AddCandy(wrappedClassic2);
Console.WriteLine("вторая классическая конфета создана, упакована и добавлена в коробку.");

Console.WriteLine("\nдегустация");

Console.Write("ем конфету 1: ");
wrappedCaramel.Unpack().Eat();

Console.Write("ем конфету 1: ");
wrappedClassic.Unpack().Eat();


Console.WriteLine("\nвремя работы");
Console.WriteLine($"время работы карамельной фабрики: {caramelFactory.WorkTime}");
Console.WriteLine($"время работы классической фабрики: {classicFactory.WorkTime}");

Console.WriteLine("\nстатистика стоимости:");
Console.WriteLine($"стоимость коробки: {box.CalculateTotalCost()}");

Console.ReadLine();
