Console.WriteLine("Введите год, который вы хотите проверить: является ли он високосным\nПределы от 2000д.н.э до 2000 н.э.");

int.TryParse(Console.ReadLine(), out int year);

if ((year < -2000) || (year > 2000))
{
    Console.WriteLine("Вы вышли за пределы допустимого значения года");
}
else if (year == 0)
{
    Console.WriteLine("0 года не существует");
}
else
{
    int q_year = Math.Abs(year);

    if (year % 4 == 0)
    {
        if (year <= 0)
        {
            Console.WriteLine($"{q_year} год до нашей эры - високосный");
        }
        else
        {
            Console.WriteLine($"{q_year} год нашей эры - високосный");
        }
    }
    else
    {
        if (year <= 0)
        {
            Console.WriteLine($"{q_year} год до нашей эры - не високосный");
        }
        else
        {
            Console.WriteLine($"{q_year} год нашей эры - не високосный");
        }
    }
}
