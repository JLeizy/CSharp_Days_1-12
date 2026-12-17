Console.WriteLine("Введите индуктивность: ");
double.TryParse(Console.ReadLine(), out double L);
Console.WriteLine("Введите емкость: ");
double.TryParse(Console.ReadLine(), out double C);
const double Pi = 3.14159;

double T = 2 * Pi * Math.Sqrt(L * C);
double V = 1 / T;
Console.WriteLine($"Период T: {T:f2} секунд \nЧастота V: {V:f2} герц");