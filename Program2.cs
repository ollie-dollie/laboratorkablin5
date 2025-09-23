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
    for (int i = c; i <= d; i++)
    {

        if (i % 2 == 0)
        {
            s++;
        }
    }
    Console.WriteLine($"Количество четных чисел в диапазоне [{c};{d}]: {s}");
} 


