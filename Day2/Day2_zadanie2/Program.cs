Console.WriteLine("Введите координаты точек A и B");
Console.Write("Введите координаты точки A:");
double.TryParse(Console.ReadLine(), out double a1);
double.TryParse(Console.ReadLine(), out double a2);

Console.Write("Введите координаты точки B:");
double.TryParse(Console.ReadLine(), out double b1);
double.TryParse(Console.ReadLine(), out double b2);

double o1 = 0;
double o2 = 0;

double A = Math.Pow((a1 - o1), 2) + Math.Pow((a2 - o2), 2);  
double B = Math.Pow((b1 - o1), 2) + Math.Pow((b2 - o2), 2); 

if(A > B)
{
    Console.WriteLine("Точка А дальше");
}
else if(B > A)
{
    Console.WriteLine("Точка B дальше");
}
else
{
    Console.WriteLine("Точки равноудалены");
}