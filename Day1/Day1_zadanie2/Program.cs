Console.WriteLine("Введите значения для рассчета\n Введите k:");
double.TryParse(Console.ReadLine(), out double k);

Console.WriteLine("Введите значение для y:");
double.TryParse(Console.ReadLine(), out double y);

double u = ((Math.Log(k - y)) + Math.Pow(y, 4)) / (Math.Exp(y) + (2.355*Math.Pow(k, 2)));
Console.WriteLine($"Результат: {u}");
