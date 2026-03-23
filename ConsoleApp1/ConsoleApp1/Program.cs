using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Оберіть варіант:");
        Console.WriteLine("1 - Варіант №1 (sin, log, cos)");
        Console.WriteLine("2 - Варіант №2 (tg(x))");
        Console.WriteLine("3 - Варіант №3 (sin, cos, tg)");
        Console.WriteLine("4 - Варіант №4 (a і x)");

        Console.Write("Ваш вибір: ");
        string mainChoice = Console.ReadLine();

        switch (mainChoice)
        {
            case "1":
                Variant1();
                break;
            case "2":
                Variant2();
                break;
            case "3":
                Variant3();
                break;
            case "4":
                Variant4();
                break;
            default:
                Console.WriteLine("Невірний вибір.");
                break;
        }
    }

    // ---------------- ВАРІАНТ 1 ----------------
    static void Variant1()
    {
        Console.WriteLine("\nВАРІАНТ №1");
        Console.WriteLine("1 -> z = sin²(x)");
        Console.WriteLine("2 -> z = log²(x)");
        Console.WriteLine("3 -> z = 1 / cos(x³)");

        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        Console.Write("Введіть x: ");
        double x = double.Parse(Console.ReadLine());

        switch (choice)
        {
            case "1":
                Console.WriteLine("Формула: z = sin²(x)");
                Console.WriteLine($"Результат: {Math.Pow(Math.Sin(x), 2)}");
                break;

            case "2":
                Console.WriteLine("Формула: z = log²(x)");
                if (x > 0)
                    Console.WriteLine($"Результат: {Math.Pow(Math.Log10(x), 2)}");
                else
                    Console.WriteLine("Помилка: x має бути > 0");
                break;

            case "3":
                Console.WriteLine("Формула: z = 1 / cos(x³)");
                double cos = Math.Cos(Math.Pow(x, 3));
                if (cos != 0)
                    Console.WriteLine($"Результат: {1 / cos}");
                else
                    Console.WriteLine("Помилка: cos(x³) = 0");
                break;

            default:
                Console.WriteLine("Невірний вибір");
                break;
        }
    }

    // ---------------- ВАРІАНТ 2 ----------------
    static void Variant2()
    {
        Console.WriteLine("\nВАРІАНТ №2");
        Console.WriteLine("A -> z = √tg(x)");
        Console.WriteLine("B -> z = 1 / tg(x)");
        Console.WriteLine("C -> z = ln(tg(x))");

        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        Console.Write("Введіть x: ");
        double x = double.Parse(Console.ReadLine());

        double tg = Math.Tan(x);

        switch (choice)
        {
            case "A":
            case "a":
                Console.WriteLine("Формула: z = √tg(x)");
                if (tg >= 0)
                    Console.WriteLine($"Результат: {Math.Sqrt(tg)}");
                else
                    Console.WriteLine("Помилка: tg(x) < 0");
                break;

            case "B":
            case "b":
                Console.WriteLine("Формула: z = 1 / tg(x)");
                if (tg != 0)
                    Console.WriteLine($"Результат: {1 / tg}");
                else
                    Console.WriteLine("Помилка: tg(x) = 0");
                break;

            case "C":
            case "c":
                Console.WriteLine("Формула: z = ln(tg(x))");
                if (tg > 0)
                    Console.WriteLine($"Результат: {Math.Log(tg)}");
                else
                    Console.WriteLine("Помилка: tg(x) ≤ 0");
                break;

            default:
                Console.WriteLine("Невірний вибір");
                break;
        }
    }

    // ---------------- ВАРІАНТ 3 ----------------
    static void Variant3()
    {
        Console.WriteLine("\nВАРІАНТ №3");
        Console.WriteLine("100 -> z = √sin(x)");
        Console.WriteLine("200 -> z = 1 / cos(x)");
        Console.WriteLine("250 -> z = ln(|tg(x)|)");

        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        Console.Write("Введіть x: ");
        double x = double.Parse(Console.ReadLine());

        switch (choice)
        {
            case "100":
                Console.WriteLine("Формула: z = √sin(x)");
                if (Math.Sin(x) >= 0)
                    Console.WriteLine($"Результат: {Math.Sqrt(Math.Sin(x))}");
                else
                    Console.WriteLine("Помилка: sin(x) < 0");
                break;

            case "200":
                Console.WriteLine("Формула: z = 1 / cos(x)");
                if (Math.Cos(x) != 0)
                    Console.WriteLine($"Результат: {1 / Math.Cos(x)}");
                else
                    Console.WriteLine("Помилка: cos(x) = 0");
                break;

            case "250":
                Console.WriteLine("Формула: z = ln(|tg(x)|)");
                double tg = Math.Tan(x);
                if (tg != 0)
                    Console.WriteLine($"Результат: {Math.Log(Math.Abs(tg))}");
                else
                    Console.WriteLine("Помилка: tg(x) = 0");
                break;

            default:
                Console.WriteLine("Невірний вибір");
                break;
        }
    }

    // ---------------- ВАРІАНТ 4 ----------------
    static void Variant4()
    {
        Console.WriteLine("\nВАРІАНТ №4");
        Console.WriteLine("1 -> z = √(a + sin(x))");
        Console.WriteLine("2 -> z = √sin(ax)");
        Console.WriteLine("3 -> z = ln(a - x)");

        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        Console.Write("Введіть a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Введіть x: ");
        double x = double.Parse(Console.ReadLine());

        switch (choice)
        {
            case "1":
                Console.WriteLine("Формула: z = √(a + sin(x))");
                if (a + Math.Sin(x) >= 0)
                    Console.WriteLine($"Результат: {Math.Sqrt(a + Math.Sin(x))}");
                else
                    Console.WriteLine("Помилка!");
                break;

            case "2":
                Console.WriteLine("Формула: z = √sin(ax)");
                if (Math.Sin(a * x) >= 0)
                    Console.WriteLine($"Результат: {Math.Sqrt(Math.Sin(a * x))}");
                else
                    Console.WriteLine("Помилка!");
                break;

            case "3":
                Console.WriteLine("Формула: z = ln(a - x)");
                if (a - x > 0)
                    Console.WriteLine($"Результат: {Math.Log(a - x)}");
                else
                    Console.WriteLine("Помилка!");
                break;

            default:
                Console.WriteLine("Невірний вибір");
                break;
        }
    }
}