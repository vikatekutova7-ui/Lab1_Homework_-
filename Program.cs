using System;

class Program
{
    static void Main(string[] args)
    {
        // Задание 1
        Console.WriteLine("Введите целое число:");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите целое число:");
        int num2 = Convert.ToInt32(Console.ReadLine());

        int sum = num1 + num2;
        int difference = num1 - num2;
        int product = num1 * num2;
        double quotient = (double)num1 / num2;

        Console.WriteLine($"сумма: {sum}");
        Console.WriteLine($"разность: {difference}");
        Console.WriteLine($"произведение: {product}");
        Console.WriteLine($"частное: {quotient}");
        Console.WriteLine();
        // Задание 2
        Console.WriteLine("Введите ваше имя:");
        string name = Console.ReadLine();
        Console.WriteLine("Введите ваш возраст:");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите ваш любимый язык программирования:");
        string language = Console.ReadLine();

        Console.WriteLine($"Привет, {name}!");
        Console.WriteLine($"Тебе {age} лет.");
        Console.WriteLine($"Твой любимый язык программирования — {language}.");
        Console.WriteLine();
        // Задание 3
        Console.WriteLine("Введите a, b и c:");
        int a = Convert.ToInt32(Console.ReadLine());
        int b = Convert.ToInt32(Console.ReadLine());
        int c = Convert.ToInt32(Console.ReadLine());

        int x = 5;
        int f = a * x * x + b * x + c;
        Console.WriteLine($"f(5) = {f}");
        Console.WriteLine();
        // Задание 4
        Console.WriteLine("Введите ваше имя:");
        string name1 = Console.ReadLine();
        Console.WriteLine("Введите ваш возраст:");
        int age1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите ваш город:");
        string city = Console.ReadLine();
        Console.WriteLine("Введите ваше любимое число:");
        int favoritenum = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Введите температуру в °C:");
        double tempCel = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"Привет, {name1}!");
        Console.WriteLine($"Тебе {age1} лет.");
        Console.WriteLine($"В следующем году тебе будет {age1 + 1}.");
        Console.WriteLine();
        Console.WriteLine($"Ты живешь в городе {city}.");
        Console.WriteLine($"Твое любимое число {favoritenum} (в квадрате {favoritenum * favoritenum})");
        Console.WriteLine();
        double tempFahren = tempCel * 9 / 5 + 32;
        Console.WriteLine($"Температура за окном: ");
        Console.WriteLine($"- В Цельсиях: {tempCel}°C") ;
        Console.WriteLine($"- В Фаренгейта: {tempFahren}°F");
        
    }
}
