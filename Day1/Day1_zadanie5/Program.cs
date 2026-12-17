Console.WriteLine("Введите x: ");
double.TryParse(Console.ReadLine(), out double p);
Console.WriteLine("Введите p: ");
double.TryParse(Console.ReadLine(), out double x);

double b = Math.Sin(Math.Pow(p, 2)) + Math.Pow(x, 3);
const double e = 2.71828;
double a = Math.Pow(e, Math.Sqrt(Math.Abs(x)));

double y = Math.Pow(a, 3) / Math.Pow(b, 2);
Console.WriteLine($"Ваш ответ: {y}");