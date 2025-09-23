Console.WriteLine("Введите a");
int a = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите b");
int b = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите c");
int c = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите d");
int d = Convert.ToInt32(Console.ReadLine());

if (a > b || b > c || c > d)
{
    Console.WriteLine("Ошибка! Условие нарушено!");
}
else
{
    int s = 0;
    int i = c;
    while (i <= d)
    {
        if (i % 2 == 0)
        {
            s++;
        }
        i++;
    }
    Console.WriteLine($"Количество четных чисел в диапазоне [{c};{d}]: {s}");
}


