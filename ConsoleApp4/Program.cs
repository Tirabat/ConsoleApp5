static int ReadInt(string q)
{
    while (true)
    {
        Console.Write(q);
        string a = Console.ReadLine();

        if(int.TryParse(a, out int val))
        {
            return val;
        }
        Console.WriteLine("Это не число");
    }
}

static void Task1()
{
    int a = ReadInt("Сколько чисел будет в массиве: ");

    int[] arr = new int[a];


    for (int i = 0; i < a; i++)
    {
        arr[i] = ReadInt($"Элемент {i + 1}: ");
    }

    for (int i = 0; i < arr.Length; i++)
        Console.Write($"{arr[i]} ");
    Console.WriteLine();

    Console.WriteLine($"Длина массива: {arr.Length}");
}

static void Task2()
{
    int[] arr = { 5, 3, 8, 1, 9 };
    int max = arr[0];
    int min = arr[0];
    int sum = 0;

    for (int i = 0; i < arr.Length; i++)
    {
        sum += arr[i];
        if (arr[i] > max) max = arr[i];
        if (arr[i] < min) min = arr[i];
    }

    double middle = (double)sum / arr.Length;

    Console.WriteLine($"Сумма: {sum}");
    Console.WriteLine($"Среднее: {middle:F2}");
    Console.WriteLine($"Min: {min}");
    Console.WriteLine($"Max: {max}");
}

static void Task3()
{
    int[] arr = { 3, 7, 3, 9, 3, 1 };
    int a = ReadInt("Введите число: ");
    bool c = false;
    int count = 0;

    Console.WriteLine("Найдено на индексах: ");
    for (int i = 0; i < arr.Length; i++)
    {
        if (a == arr[i])
        {
            Console.Write($"{i} ");
            c = true;
            count++;
        }
    }
    if(!c)
    {
        Console.WriteLine("Не найдено");
    }
    else
    {
        Console.Write($"Всего вхождений: {count}");
    }
}

static void Task4()
{
    int[] arr = { 1, 2, 3, 4, 5 };

    Console.Write("До: ");

    for (int i = 0; i < arr.Length; i++)
    {
        Console.Write($" {arr[i]} ");
    }
    Console.WriteLine();
    for (int i = 0; i < arr.Length / 2; i++)
    {
        int temp = arr[i];
        arr[i] = arr[arr.Length - 1 - i];
        arr[arr.Length - 1 - i] = temp;
    }
    Console.WriteLine();
    Console.Write("После: ");
    for (int i = 0; i < arr.Length; i++)
    {
        Console.Write($" {arr[i]} ");
    }
}

static void Task5()
{
    int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
    int even = 0;
    int odd = 0;

    Console.Write("Чётные: ");
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] % 2 == 0)
        {
            Console.Write($"{arr[i]} ");
            even++;
        }
    }
    Console.WriteLine();
    Console.Write("Нечетные: ");
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] % 2 != 0)
        {
            Console.Write($"{arr[i]} ");
            odd++;
        }
    }
    Console.WriteLine();
    Console.WriteLine($"Количество четных: {even}");
    Console.WriteLine($"Количество нечетных: {odd}");
}

static void StaicMassiv()
{
    int a = ReadInt("Сколько чисел будет в массиве: ");
    int[] arr = new int[a];

    int sum = 0;
    
    for(int i = 0; i < arr.Length; i++)
    {
        int b = ReadInt("Введите число в массив: ");
        arr[i] = b;
    }
    Console.WriteLine();

    int min = arr[0];
    int max = arr[0];

    for (int i = 0; i < arr.Length; i++)
    {
        sum += arr[i];
        if (arr[i] < min)
        {
            min = arr[i];
        }
        if (arr[i] > max)
        {
            max = arr[i];
        }
    }
    Console.WriteLine();

    double middle = (double)sum/arr.Length;
    Console.WriteLine($"Сумма: {sum}");
    Console.WriteLine($"Среднее: {middle}");
    Console.WriteLine($"Минимальное: {min}");
    Console.WriteLine($"Максимальное: {max}");
}