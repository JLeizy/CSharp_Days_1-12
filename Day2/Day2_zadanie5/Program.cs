Console.WriteLine("Введите значения для проверки: попадает ли точка в заданную область графика");
Console.Write("Введите x:");
double.TryParse(Console.ReadLine(), out double x);
Console.Write("Введите y:");
double.TryParse(Console.ReadLine(), out double y);

double yPr = Math.Pow(x, 2) + 2;

if(x >= 0  && y >= 0) // 1 четверть
{
    if (x <= 1.41421 && y <= yPr)
    {
        Console.WriteLine("Точка попадает");
    }
    else 
    {
        Console.WriteLine("Точка не поподает");
    }
}
else if (x <= 0 && y >= 0) // 2 четверть
{
    if(x >= -1.41421 && y <= yPr)
    {
        Console.WriteLine("Точка попадает");
    }
    else 
    {
        Console.WriteLine("Точка не поподает");
    }
}
else // 3 и 4 четверти
{
    Console.WriteLine("Точка не поподает");
}