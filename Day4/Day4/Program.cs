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

                int size = 11;
                Array mass = Array.CreateInstance(typeof(int), size);

                Console.WriteLine("Введите элементы массива: ");
                for(int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0); i++)
                {
                    int value;
                    while(true)
                    {
                        if (int.TryParse(Console.ReadLine(), out value))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Что-то не то");
                        }
                    }
                    mass.SetValue(value, i);
                }

                int sum = 0, count = 0;
                for (int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0); i++)
                {
                    sum += (int)mass.GetValue(i);
                    count++;
                }

                double sred = (double)sum / count;

                int count_rez = 0;
                for (int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0); i++)
                {
                    if(Math.Abs((int)mass.GetValue(i)) > sred)
                    {
                        count_rez++;
                    }
                }

                Console.WriteLine($"Количество элементов,  абсолютное значение которых больше среднего арифметического: {count_rez}");
                break;
            }

        case 2:
            {
                Console.WriteLine("Вы выбрали 2-ое задание");

                int size = 17;

                Array mass = Array.CreateInstance(typeof(int), size);
                Console.WriteLine("Введите элементы массива: ");

                for(int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0); i++)
                {
                    int value;
                    while (true)
                    {
                        if (int.TryParse(Console.ReadLine(), out value))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Что-то не то");
                        }
                    }
                    mass.SetValue(value, i);
                }

                int sum = 0;

                for(int i = mass.GetLowerBound(0);i <= mass.GetUpperBound(0); i++)
                {
                    sum += ((int)mass.GetValue(i) / 10) + ((int)mass.GetValue(i) % 10);
                }
                Console.WriteLine($"Сумма: {sum}");
                break;
            }

        case 3:
            {
                Console.WriteLine("Вы выбрали 3-ее задание");

                int size;
                do
                {
                    Console.WriteLine("Введите количество ваших двоичных чисел: ");
                    int.TryParse(Console.ReadLine(), out size);

                } while (size <= 0);

                int[][] mass = new int[size][];
                Console.WriteLine("Введите двухзначные числа)");

                for (int i = 0; i < size; i++)
                {
                    Console.Write($"Введите элемент mass[{i}]: ");
                    while (true)
                    {
                        string value = Console.ReadLine();
                        if (value.Length == 0)
                        {
                            Console.WriteLine("Пустая строка");
                            continue;
                        }

                        bool g = true;
                        int[] temp = new int[value.Length];
                        for (int j = 0; j < value.Length; j++)
                        {
                            if (value[j] != '0' && value[j] != '1')
                            {
                                g = false;
                                break;
                            }
                            temp[j] = value[j] - '0';
                        }

                        if (!g)
                        {
                            Console.WriteLine("Строка должна состоять только из 0 и 1");
                            continue;
                        }
                        mass[i] = temp;
                        break;
                    }
                }

                for (int i = 0; i < mass.Length; i++)
                {
                    int q = mass[i].Length % 4;
                    if (q != 0)
                    {
                        int t = mass[i].Length + (4 - q);
                        int[] padded = new int[t];
                        int zeros = t - mass[i].Length;
                        for (int z = 0; z < zeros; z++)
                        {
                            padded[z] = 0;
                        }
                        for (int k = 0; k < mass[i].Length; k++)
                        {
                            padded[zeros + k] = mass[i][k];
                        }
                        mass[i] = padded;
                    }
                }

                for (int i = 0; i < mass.Length; i++)
                {
                    int[] s = mass[i];
                    string rez = "";

                    while (s.Length > 0)
                    {
                        int[] last_4 = s[^4..];
                        s = s[..^4];

                        int num = 0, p = 1;
                        for (int k = last_4.Length - 1; k >= 0; k--)
                        {
                            num += last_4[k] * p;
                            p *= 2;
                        }

                        char sexteen_16;
                        if (num < 10)
                        {
                            sexteen_16 = (char)('0' + num);
                        }
                        else
                        {
                            sexteen_16 = (char)('A' + (num - 10));
                        }
                        rez = sexteen_16 + rez;
                    }

                    string bin = "";
                    for (int k = 0; k < mass[i].Length; k++)
                    {
                        bin = bin + mass[i][k];
                    }

                    Console.WriteLine($"Элемент: {bin} - {rez}");
                }

                break;
            }

        case 4:
            {
                Console.WriteLine("Вы выбрали 4-ое задание");

                Array mass = Array.CreateInstance(typeof(double), 5, 6);

                Console.WriteLine("Введите элементы массива: ");

                for(int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0); i++)
                {
                    for (int j = mass.GetLowerBound(1); j <= mass.GetUpperBound(1); j++)
                    {
                        double value;
                        while(true)
                        {
                            if (double.TryParse(Console.ReadLine(), out value))
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Что-то не так");
                            }
                        }
                        mass.SetValue(value, i, j);
                    }
                }

                for(int j = mass.GetLowerBound(1); j <= mass.GetUpperBound(1);j++)
                {
                    double sred = 0.0;
                    double sum = 0.0;
                    int count = 0;

                    for (int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0);i++)
                    {
                        if((double)mass.GetValue(i, j) > 0)
                        {
                            sum += (double)mass.GetValue(i, j);
                            count++;
                        }
                    }
                    sred = sum / count;
                    Console.WriteLine($"Среднее арифметическое стоблца {j}: {sred}");

                }

                break;
            }
        case 5:
            {
                Console.WriteLine("Вы выбрали 5-ое задание");

                int size;
                do
                {
                    Console.WriteLine("Введите размер матрицы: ");
                    int.TryParse(Console.ReadLine(), out size);

                } while (size <= 0);

                Array mass = Array.CreateInstance(typeof(int), size, size);

                int value = 1;
                int left = 0, right = size - 1, top = 0, bot = size - 1;

                while(value <= size * size)
                {
                    for(int i = left; i <= right; i++)
                    {
                        mass.SetValue(value++, top, i);
                    }
                    top++;

                    for (int i = top; i <= bot; i++)
                    {
                        mass.SetValue(value++, i, right);
                    }
                    right--;

                    for (int i = right; i >= left; i--)
                    {
                        mass.SetValue(value++, bot, i);
                    }
                    bot--;

                    for (int i = bot; i >= top; i--)
                    {
                        mass.SetValue(value++, i, left);
                    }
                    left++;
                }

                for(int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0); i++)
                {
                    for (int j = mass.GetLowerBound(1); j <= mass.GetUpperBound(1); j++)
                    {
                        int val = (int)mass.GetValue(i, j);

                        if (val < 10)
                        {
                            Console.Write($"0{val} ");
                        }
                        else
                        {
                            Console.Write($"{val} ");
                        }
                    }
                    Console.WriteLine();
                }

                 break;
            }

        case 6:
            {
                Console.WriteLine("Вы выбрали 6-ое задание");

                int row, col;
                do
                {
                    Console.WriteLine("Введите строки");
                    int.TryParse(Console.ReadLine(), out row);
                } while (row < 1);

                do
                {
                    Console.WriteLine("Введите столбцы");
                    int.TryParse(Console.ReadLine(), out col);
                } while (col < 1);

                Array matrix = Array.CreateInstance(typeof(int), row, col);

                for(int i = matrix.GetLowerBound(0); i <= matrix.GetUpperBound(0);i++)
                {
                    for(int j = matrix.GetLowerBound(1); j <= matrix.GetUpperBound(1);j++)
                    {
                        matrix.SetValue(Random.Shared.Next(-100, 101),i, j);
                    }
                }

                for(int i = matrix.GetLowerBound(0); i <= matrix.GetUpperBound(0);i++)
                {
                    for(int j = matrix.GetLowerBound(1); j <= matrix.GetUpperBound(1); j++)
                    {
                        int value = -1 * (3 * (int)matrix.GetValue(i, j));
                        matrix.SetValue(value, i, j);
                    }
                }

                for(int i = matrix.GetLowerBound(0);i <= matrix.GetUpperBound(0);i++)
                {
                    for( int j = matrix.GetLowerBound(1);j <= matrix.GetUpperBound(1);j++)
                    {
                        Console.Write($"{matrix.GetValue(i, j)} ");
                    }
                    Console.WriteLine();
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
