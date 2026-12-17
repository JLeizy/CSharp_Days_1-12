Console.Write("Введите любое двухзначное число:");
int.TryParse(Console.ReadLine(), out int num);
int des = num / 10;
int ed = num % 10;
if(des == 3 || ed == 3 || des == 7 || ed == 7)
{
    Console.WriteLine("Цифра 3 или 7 входят в ваше двухзначное число");
}
else
{
    Console.WriteLine("Цифра 3 или 7 не входят в ваше двухзначное число");
}

if ((des == 4 && ed == 8) || (des == 8 && ed == 4) || des == 9 || ed == 9)

{
    Console.WriteLine("Цифра 4 или 8 либо цифра 9 входят в ваше двухзначное число");
}

else
{
    Console.WriteLine("Цифра 4 или 8 либо цифра 9 не входят в ваше двухзначное число");
}