Console.WriteLine("Введите координаты точек и радиус вашей окружности");
Console.Write("x: ");
double.TryParse(Console.ReadLine(), out double x);

Console.Write("y: ");
double.TryParse(Console.ReadLine(), out double y);
Console.Write("R: ");
double.TryParse(Console.ReadLine(), out double R);

double y_okr = Math.Sqrt(Math.Pow(R, 2) - Math.Pow(x, 2));

if(x >= 0 && y >=0) // 1
{
    if(x <= R && y <= y_okr)
    {
        Console.WriteLine("Точка лежит внутри окружности");
    }
    else
    {
        Console.WriteLine("Точка не лежит внутри окружности");
    }
}

else if(x <= 0 && y >= 0) //2
{
    if(x >= -R && y <= y_okr)
    {
        Console.WriteLine("Точка лежит внутри окружности");
    }
    else
    {
        Console.WriteLine("Точка не лежит внутри окружности");
    }
}

else if(x <= 0 && y <= 0) // 3
{
    if(x >= -R && y >= -y_okr)
    {
        Console.WriteLine("Точка лежит внутри окружности");
    }
    else
    {
        Console.WriteLine("Точка не лежит внутри окружности");
    }
}

else if(x >= 0 && y <= 0) // 4
{
    if(x <= R && y >= -y_okr)
    {
        Console.WriteLine("Точка лежит внутри окружности");
    }
    else
    {
        Console.WriteLine("Точка не лежит внутри окружности");
    }
}