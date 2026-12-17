Console.WriteLine("Введите значения для рассчета\n Введите: h");
double.TryParse(Console.ReadLine(), out double h);
Console.WriteLine("Введите y:");
double.TryParse(Console.ReadLine(), out double y);

double a = (Math.Tan(Math.Pow(y, 3) - Math.Pow(h, 4)) + Math.Pow(h, 2)) / (Math.Pow(Math.Sin(h), 3) + y);
Console.WriteLine($"Ваш результат: {a}");