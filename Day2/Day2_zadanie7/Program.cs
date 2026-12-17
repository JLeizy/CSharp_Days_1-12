Console.WriteLine("Введите необходимые параметры для вычисления");
Console.Write("x: ");
double.TryParse(Console.ReadLine(), out double x);

Console.Write("b: ");
double.TryParse(Console.ReadLine(), out double b);

Console.Write("m: ");
double.TryParse(Console.ReadLine(), out double m);

Console.Write("n: ");
double.TryParse(Console.ReadLine(), out double n);

if(Math.Abs(b*m) > Math.Pow(x, 2))
{
    double y = Math.Sin(b * m + Math.Cos(n * x));
    Console.WriteLine($"Ваш результат: {y}");
}
else if(Math.Abs(b*m) < Math.Pow(x, 2))
{
    double y = Math.Cos(b*m -  Math.Sin(x));
    Console.WriteLine($"Ваш результат: {y}");
}
else
{
    double y = Math.Sqrt(Math.Exp(Math.Abs(Math.Cos(x))) + Math.Sqrt(Math.Abs(b * m * x)));
    Console.WriteLine($"Ваш результат: {y}");
}
