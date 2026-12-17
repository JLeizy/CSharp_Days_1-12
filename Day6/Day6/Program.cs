using System.Text;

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
                /*
                 через stirng
                 string a = "Hello";                         
                 string b = new string('x', 3);              
                 string c = new string(chars);              
                 string d = new string(chars, 1, 3);         
                 string e = $"{name} {age}";                 
                 string f = "a" + "b";   
                
                 через char[] → string
                 char[] chars = { 'H', 'e', 'l', 'l', 'o' };
                 string s = new string(chars);               
                 string p = new string(chars, 1, 3);       
                
                 через StringBuilder
                 var sb1 = new StringBuilder();              
                 var sb2 = new StringBuilder(256);          
                 var sb3 = new StringBuilder("Hello");       
                 var sb4 = new StringBuilder("Hello", 256);  
                 var sb5 = new StringBuilder("Hello World", 6, 5, 256); 
                 var sb6 = new StringBuilder(100, 1000);     
                 */


                char[] mass = new char[12];
                Console.WriteLine("Введите элементы массива");

                for(int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0); i++)
                {
                    char value;
                    while (true)
                    {
                        if (char.TryParse(Console.ReadLine(), out value))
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

                for (int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0); i++)
                {
                    if (char.IsDigit(mass[i]))
                    {
                        mass.SetValue('!', i);
                    }
                }
                Console.WriteLine("Результат");
                for(int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0); i++)
                {
                    char s = (char)mass.GetValue(i);
                    Console.WriteLine($"символ {i}: {s}");
                }

                break;
            }

        case 2:
            {
                Console.WriteLine("Вы выбрали 2-ое задание");

                char[] mass = new char[12];
                Console.WriteLine("Введите элементы массива");

                for (int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0); i++)
                {
                    char value;
                    while (true)
                    {
                        if (char.TryParse(Console.ReadLine(), out value))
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

                int max = 0, cur = 0;
                for(int i = mass.GetLowerBound(0); i<=mass.GetUpperBound(0); i++)
                {
                    if(!char.IsLetter(mass[i]))
                    {
                        cur++;
                        if(cur > max)
                        {
                            max = cur;
                        }
                        else
                        {
                            cur = 0;
                        }
                    }
                }
                Console.WriteLine($"Длина максимальной серии символов, отличных от букв: {max}");
                break;
            }

        case 3:
            {
                Console.WriteLine("Вы выбрали 3-ее задание");

                char[] mass = new char[23];
                Console.WriteLine("Введите элементы массива");

                for (int i = mass.GetLowerBound(0); i <= mass.GetUpperBound(0); i++)
                {
                    char value;
                    while (true)
                    {
                        if (char.TryParse(Console.ReadLine(), out value))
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
                
                int start = 0, end = mass.Length-1;
                bool flag = true;

                while(start < end)
                {
                    while(start < end && mass[start] == ' ')
                    {
                        start++;
                    }

                    while(end > start && mass[end] == ' ')
                    {
                        end--;
                    }

                    if (mass[start] != mass[end])
                    {
                        flag = false;
                        break;
                    }
                    start++;
                    end--;
                }

                if (flag)
                {
                    Console.WriteLine("Палиндром");
                }
                else
                {
                    Console.WriteLine("Непалиндром");
                }
                break;
            }

        case 4:
            {
                Console.WriteLine("Вы выбрали 4-ое задание");

                var sb = new StringBuilder();
                Console.WriteLine("Введите текст");
                string s = Console.ReadLine();
                sb.Append(s);
                sb[0] = ' ';
                sb[sb.Length - 1] = '.';
                Console.WriteLine($"Итоговая строка: {sb.ToString()}");

                break;
            }
        case 5:
            {
                Console.WriteLine("Вы выбрали 5-ое задание");

                var sb = new StringBuilder();
                Console.WriteLine("Введите текст");
                string s = Console.ReadLine();
                sb.Append(s);
                
                for(int i = 0; i < sb.Length; i++)
                {
                    if ((sb[i] >= 'А' && sb[i] <= 'Я') || (sb[i] >= 'а' && sb[i] <= 'я') || sb[i] == 'Ё' || sb[i] == 'ё')
                    {
                        sb[i] = '*';
                    }
                }
                Console.WriteLine($"Ваша строка: {sb.ToString()}");

                break;
            }

        case 6:
            {
                Console.WriteLine("Вы выбрали 6-ое задание");

                Console.WriteLine("Введите две строки");
                string s1 = Console.ReadLine();
                string s2 = Console.ReadLine();
                string rez = "";

                for(int i = 0; i < s1.Length; i++)
                {
                    char c = s1[i];
                    if(!s2.Contains(c))
                    {
                        rez += c;
                    }
                }
                Console.WriteLine($"Результат: {rez}");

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
