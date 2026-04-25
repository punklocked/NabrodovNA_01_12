using ClassLibrary1;

Console.WriteLine("Программа запущена");

Estate estate = new Estate("Куйбышева 17", 134000.0, 98);
Console.WriteLine(Estate.GetInfo(estate));

EstateClass.EstateChild childEstate = new EstateClass.EstateChild("Куйбышева 19", 164000, 240, 0.4);
Console.WriteLine(ClassLibrary1.Estate.GetInfo());

Estate[] estatesArray = { };
for (int i = 0; i < 3; i++)
{
    estatesArray[i] = new Estate($"Куйбышева {i + 3}", 134000, 120);

}

Console.WriteLine("Вычисление среднего качества Q: " + CalculateAverageQ());
RemoveAt(0);
Console.WriteLine("Вычисление среднего качества Q: " + CalculateAverageQ());
RemoveAt( { 0, 1} );
Console.WriteLine("Вычисление среднего качества Q: " + CalculateAverageQ());