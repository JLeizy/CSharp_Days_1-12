Console.Write("Введите целое число k: ");
int.TryParse(Console.ReadLine(), out int k);
int d = k % 7;
String Day(int d) => d switch
{
    1 => "Понедельник",
    2 => "Вторник",
    3 => "Среда",
    4 => "Четверг",
    5 => "Пятница",
    6 => "Суббота",
    0 => "Воскресение",
    _ => "Некорректное значение" 
};
Console.WriteLine(Day(d));