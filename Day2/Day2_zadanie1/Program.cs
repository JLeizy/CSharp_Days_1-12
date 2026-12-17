Console.WriteLine("Введите числа");
Console.Write("Введите n:");
double.TryParse(Console.ReadLine(), out double n);
Console.Write("Введите m:");
double.TryParse(Console.ReadLine(), out double m);
Console.Write("Введите k:");
double.TryParse(Console.ReadLine(), out double k);
Console.Write("Введите l:");
double.TryParse(Console.ReadLine(), out double l);
if ((n + m > k) && !(n > k) || (m < l))
{
    Console.WriteLine("Условие верное");
}
else
{
    Console.WriteLine("Условие некорректное");
}
