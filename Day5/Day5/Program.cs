using System.Transactions;

bool f = true;

while (f)
{
    Console.Write("Выберите желаемое задание\n1 - задание№1\n2 - задание№2\n3 - задание№3\n4 - задание№4\n5 - задание№5\n6 - задание№6\n0 - выход\nЗадание: ");
    int.TryParse(Console.ReadLine(), out int choice);
    switch (choice)
    {
        case 1:
            {
                Console.WriteLine("Вы выбрали 1-ое задание");

                int max(int a, int b)
                {
                    int rezult = 0;
                    if (a > b)
                    {
                        rezult = a;
                        return rezult;
                    }
                    else if (a < b)
                    {
                        rezult = b;
                        return rezult;
                    }
                    else
                    {
                        return a;
                    }
                }

                Console.Write("Введите x: ");
                int.TryParse(Console.ReadLine(), out int x);

                Console.Write("Введите y: ");
                int.TryParse(Console.ReadLine(), out int y);

                int z = max(x, 2 * y - x) + max(5*x+3*y, y);
                Console.WriteLine($"Итоговое значение, после вычислений: {z}");
                break;
            }

        case 2:
            {
                Console.WriteLine("Вы выбрали 2-ое задание");

                double fun(double x , double a)
                {
                    if(x < a)
                    {
                        double y = 0;
                        return y;
                    }
                    else if(x > a)
                    {
                        double y = (x - a) / (x + a);
                        return y;
                    }
                    else
                    {
                        double y = 1.0;
                        return y;
                    }
                }

                Console.WriteLine("Введите данные для расчета значений на промежутке");
                Console.Write("Введите начало отсчета a:");
                double.TryParse(Console.ReadLine(), out double a);

                Console.Write("Введите конец отсчета b:");
                double.TryParse(Console.ReadLine(), out double b);

                Console.Write("Введите шаг h:");
                double.TryParse(Console.ReadLine(), out double h);

                for (double x = a; x <= b; x+=h)
                {
                    double y = fun(x, a);
                    Console.WriteLine($"x: {x:f2}\t|\ty: {y:f2}");
                }


                break;
            }

        case 3:
            {
                Console.WriteLine("Вы выбрали 3-ее задание");

                double y;

                void fun(double x, double a, out double y)
                {
                    if (x < a)
                    {
                        y = 0;
                    }
                    else if (x > a)
                    {
                        y = (x - a) / (x + a);
                    }
                    else
                    {
                        y = 1.0;
                    }
                }

                Console.Write("Введите начало отсчета a:");
                double.TryParse(Console.ReadLine(), out double a);

                Console.Write("Введите конец отсчета b:");
                double.TryParse(Console.ReadLine(), out double b);

                Console.Write("Введите шаг h:");
                double.TryParse(Console.ReadLine(), out double h);

                for (double x = a; x <= b; x += h)
                {
                    fun(x, a, out y);
                    Console.WriteLine($"x: {x:f2}\t|\ty: {y:f2}");
                }

                break;
            }

        case 4:
            {
                Console.WriteLine("Вы выбрали 4-ое задание");

                int max(int a, int b)
                {
                    int rezult = 0;
                    if (a > b)
                    {
                        rezult = a;
                        return rezult;
                    }
                    else if (a < b)
                    {
                        rezult = b;
                        return rezult;
                    }
                    else
                    {
                        return a;
                    }
                }

                Console.Write("Введите a: ");
                int.TryParse(Console.ReadLine(), out int a);

                Console.Write("Введите b: ");
                int.TryParse(Console.ReadLine(), out int b);

                int z = max(a, 2 * b) + max(2 * a - b, b);
                Console.WriteLine($"Итоговое значение, после вычислений: {z}");

                break;
            }
        case 5:
            {
                Console.WriteLine("Вы выбрали 5-ое задание");

                void Show_happy_numbers()
                {
                    int sum = 0;
                    for(int i = 1000; i <= 9999; i++)
                    {
                        int first_part = i / 100;
                        int second_part = i % 100;
                        if(sum_happy_numbers(first_part) == sum_happy_numbers(second_part))
                        {
                            Console.WriteLine($"Счастливое число: {i}");
                        }
                    }
                }

                int sum_happy_numbers(int n)
                {
                    int sum = 0;
                    while(n > 0)
                    {
                        sum += n % 10;
                        n /= 10;
                    }
                    return sum;
                }

                Show_happy_numbers();
                break;
            }

        case 6:
            {
                Console.WriteLine("Вы выбрали 6-ое задание");

                double SqrtK(double x, int k, int n)
                {
                    if(n == 0)
                    {
                        return 1;
                    }
                    else
                    {
                        double y = SqrtK(x, k, n - 1);
                        double rez = y - (y - x / Math.Pow(y, k - 1)) / k;
                        return rez;
                    }
                }

                Console.Write("Введите x: ");
                double.TryParse(Console.ReadLine(), out double x);
                Console.Write("Введите k: ");
                int.TryParse(Console.ReadLine() , out int k);

                for(int i = 1; i < 7; i++)
                {
                    double rez = SqrtK(x, k, i);
                    Console.WriteLine($"Результат: {rez:f7}, при N: {i}");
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
