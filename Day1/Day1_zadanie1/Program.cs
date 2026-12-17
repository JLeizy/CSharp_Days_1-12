Console.WriteLine("Введите значения для формулы\nВведите n:");
double n = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите y:");
double y = Convert.ToDouble(Console.ReadLine());
double G = (n * (y + 3.5)) + Math.Sqrt(y);
Console.WriteLine($"Ваше значение формулы: {G}");
