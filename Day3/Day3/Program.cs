bool f = true;

while (f)
{
    Console.Write("Выберите желаемое задание\n1 - задание№1\n2 - задание№2\n3 - задание№3\n4 - задание№4\n5 - задание№5\n0 - выход\nЗадание: ");
    int.TryParse(Console.ReadLine(), out int choice);
    switch (choice)
    {
        case 1:
            {
                Console.WriteLine("Вы выбрали 1-ое задание");

                Console.Write("Введите x: ");
                double.TryParse(Console.ReadLine(), out double x);

                Console.Write("Введите до какого числа вы хотите рассчитать: ");
                int.TryParse(Console.ReadLine(), out int N);
                double sum = 0;
                int power = 1;
                int fact = 1;

                for (int i = 1; i <= N; i++)
                {
                    if (i % 2 != 0)
                    {
                        sum += Math.Pow(x, power) / Factorial(fact);
                    }
                    else
                    {
                        sum += -Math.Pow(x, power) / Factorial(fact);
                    }
                    power += 2;
                    fact += 2;
                }
                Console.WriteLine($"Сумма ряда: {sum}");

                break;
            }

        case 2:
            {
                Console.WriteLine("Вы выбрали 2-ое задание");
                Console.WriteLine("Y    |   X");
                double y;

                for (double i = 0.2; i <= 2.2; i += 0.2)
                {
                    y = 1.8 * Math.Pow(i, 2) - Math.Sin(10 * i);
                    Console.WriteLine($"{y:F4} | {i:F4}");
                }

                break;
            }

        case 3:
            {
                Console.WriteLine("Вы выбрали 3-ее задание");
                Console.WriteLine("Y    |   X");
                double y;

                for (double i = -5.0; i <= 10.01; i += 0.2)
                {
                    if (i > 1)
                    {
                        y = Math.Pow(i, 2) - 3 * i + 2.5 * Math.Pow(i, 2);
                    }

                    else if (i >= 0 && i <= 1)
                    {
                        y = Math.Exp(i) + 5 + Math.Cos(0.001 * i);
                    }

                    else
                    {
                        y = Math.Pow(i, 2);
                    }

                    Console.WriteLine($"{y:F4} | {i:F4}");
                }

                break;
            }

        case 4:
            {
                Console.WriteLine("Вы выбрали 4-ое задание");

                double x;
                Console.Write("Введите начало диапазона a: ");
                double.TryParse(Console.ReadLine(), out double a);
                Console.Write("Введите конец диапазона b: ");
                double.TryParse(Console.ReadLine(), out double b);
                Console.Write("Введите шаг h: ");
                double.TryParse(Console.ReadLine(), out double h);
                Console.Write("Введите n: до какого числа k мы будем считать сумму: ");
                int.TryParse(Console.ReadLine(), out int n);

                double Y;
                double P = Math.PI;
                double razn = 0;
                if(a > b)
                {
                    double t = a;
                    a = b;
                    b = t;
                }

                if(n > 0)
                {
                    Console.WriteLine("|\tx\t|\tS(x)\t|\tY(x)\t|\t|Y - S|\t|\t");
                    for(x = a; x <= b; x += h)
                    {
                        double S = 0;
                        Y = Math.Exp(x * Math.Cos(P / 4)) * Math.Cos(x * Math.Sin(P / 4));

                        for(int k = 0; k <= n; k++)
                        {
                            S += (Math.Cos((k * P) / 4) / Factorial(k)) * Math.Pow(x, k);
                        }

                        razn = Math.Abs(Y - S);
                        Console.WriteLine($"|\t{x:F4}\t|\t{S:F4}\t|\t{Y:F4}\t|\t{razn:F4}\t|\t");
                    }
                }
                else
                {
                    Console.WriteLine("n должно быть > 0");
                }

                break;
            }
        case 5:
            {
                Console.WriteLine("Вы выбрали 5-ое задание");
                Console.WriteLine("Y    |   X");
                double y;
                for (double i = -2; i <= 2.001; i += 0.4)
                {
                    if (i > 0)
                    {
                        y = Math.Pow(i, 3.0 / 5.0);
                    }
                    else
                    {
                        double sum = 0;

                        for (int j = 1; j <= 3; j++)
                        {
                            sum += Math.Pow(i, j) / j;
                        }

                        y = Math.Pow(i, 2) + sum;

                    }
                    Console.WriteLine($"{y:F4} | {i:F4}");
                }

                break;
            }

        case 0:
            {
                Console.WriteLine("Выход из программы");
                f = false;
                break;
            }

        default:
            {
                Console.WriteLine("Такого значения нету\nПопробуйте еще раз");
                break;
            }
    }
}

long Factorial(int n)
{
    long r = 1;
    for (int i = 1; i <= n; i++)
    {
        r *= i;
    }
    return r;
}