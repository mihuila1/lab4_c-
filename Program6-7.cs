using System;
using System.Globalization;
using System.Text;

namespace Lab4.Operators;

/// <summary>
/// Консольная программа для проверки класса <see cref="Time"/> (задания 6 и 7).
/// </summary>
public static class Program
{
    /// <summary>
    /// Точка входа: консольное меню тестирования.
    /// </summary>
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Лабораторная работа №4, вариант 14: класс Time");
            Console.WriteLine("1. Конструкторы и ToString()");
            Console.WriteLine("2. Свойства Hours и Minutes");
            Console.WriteLine("3. Метод Subtract(Time) — задание 6");
            Console.WriteLine("4. Унарная операция --");
            Console.WriteLine("5. Приведение типов: (byte) и bool");
            Console.WriteLine("6. Бинарные операции +");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    TestConstructors();
                    break;
                case "2":
                    TestProperties();
                    break;
                case "3":
                    TestSubtract();
                    break;
                case "4":
                    TestDecrement();
                    break;
                case "5":
                    TestConversions();
                    break;
                case "6":
                    TestAddition();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }
        }
    }

    private static void TestConstructors()
    {
        var defaultTime = new Time();
        Console.WriteLine($"Time()           -> {defaultTime}");

        int hours = ReadInt("Часы (0..23): ", 0, 23);
        int minutes = ReadInt("Минуты (0..59): ", 0, 59);
        var parameterized = new Time((byte)hours, (byte)minutes);
        Console.WriteLine($"Time({hours}, {minutes}) -> {parameterized}");

        var copy = new Time(parameterized);
        Console.WriteLine($"Time(копия)      -> {copy}");

        try
        {
            _ = new Time(24, 0);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Time(24, 0)      -> ошибка: {ex.Message}");
        }
    }

    private static void TestProperties()
    {
        Time time = ReadTime("Введите время (ЧЧ:ММ): ");
        Console.WriteLine($"Hours = {time.Hours}, Minutes = {time.Minutes}, TotalMinutes = {time.TotalMinutes}");

        time.Hours = (byte)ReadInt("Новые часы (0..23): ", 0, 23);
        time.Minutes = (byte)ReadInt("Новые минуты (0..59): ", 0, 59);
        Console.WriteLine($"После изменения: {time}");

        try
        {
            time.Minutes = 60;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Minutes = 60 -> ошибка: {ex.Message}");
        }
    }

    private static void TestSubtract()
    {
        Time left = ReadTime("Уменьшаемое (ЧЧ:ММ): ");
        Time right = ReadTime("Вычитаемое (ЧЧ:ММ): ");

        Console.WriteLine($"{left} - {right} = {left.Subtract(right)}");
    }

    private static void TestDecrement()
    {
        Time time = ReadTime("Введите время (ЧЧ:ММ): ");
        Time result = time;
        result--;

        Console.WriteLine($"{time}-- -> {result} (исходный объект не изменён: {time})");
    }

    private static void TestConversions()
    {
        Time time = ReadTime("Введите время (ЧЧ:ММ): ");
        byte hours = (byte)time;
        bool isNotMidnight = time;

        Console.WriteLine($"(byte){time} = {hours}");
        Console.WriteLine($"bool({time}) = {isNotMidnight}");
    }

    private static void TestAddition()
    {
        Time first = ReadTime("Первое время (ЧЧ:ММ): ");
        uint minutes = ReadUInt("Количество минут (uint): ");
        Time second = ReadTime("Второе время (ЧЧ:ММ): ");

        Console.WriteLine($"{first} + {minutes} = {first + minutes}");
        Console.WriteLine($"{minutes} + {first} = {minutes + first}");
        Console.WriteLine($"{first} + {second} = {first + second}");
    }

    private static Time ReadTime(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (Time.TryParse(Console.ReadLine(), out Time? time))
            {
                return time;
            }

            Console.WriteLine("Неверный формат. Введите время как ЧЧ:ММ, например 09:30 (часы 0–23, минуты 0–59).");
        }
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value >= min
                && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }

    private static uint ReadUInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (uint.TryParse(Console.ReadLine(), NumberStyles.None, CultureInfo.InvariantCulture, out uint value))
            {
                return value;
            }

            Console.WriteLine("Введите неотрицательное целое число.");
        }
    }
}
