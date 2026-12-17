Console.Write("Введите a: ");
double.TryParse(Console.ReadLine(), out double a);
Console.Write("Введите b: ");
double.TryParse(Console.ReadLine(), out double b);

Console.WriteLine($"Сумма: {a + b}");
Console.WriteLine($"Разность: {a - b}");
Console.WriteLine($"Произведение: {a * b}");
Console.WriteLine($"Частное: {Math.Round(a / b, 2)}");