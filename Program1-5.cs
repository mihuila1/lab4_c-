using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Lab4.Collections;

/// <summary>
/// Консольная программа для проверки заданий 1–5 лабораторной работы №4 (вариант 14).
/// </summary>
public static class Program
{
    private const string StudentsFilePath = "students.txt";
    private const string TextFilePath = "text.txt";

    private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");

    /// <summary>
    /// Точка входа: консольное меню для проверки заданий.
    /// </summary>
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Лабораторная работа №4, вариант 14");
            Console.WriteLine("1. List: оставить только первые вхождения элементов");
            Console.WriteLine("2. LinkedList: поменять местами неравные «соседи» элемента E");
            Console.WriteLine("3. HashSet: языки (все / хотя бы один / никто)");
            Console.WriteLine("4. HashSet: с каких букв начинаются слова текста");
            Console.WriteLine("5. Dictionary: два лучших ученика школы № 50");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите задание: ");

            try
            {
                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        RunTask1();
                        break;
                    case "2":
                        RunTask2();
                        break;
                    case "3":
                        RunTask3();
                        break;
                    case "4":
                        RunTask4();
                        break;
                    case "5":
                        RunTask5();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }
            }
            catch (Exception ex) when (ex is IOException
                or UnauthorizedAccessException
                or FormatException
                or ArgumentException)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    private static void RunTask1()
    {
        List<int> list = ReadIntList("Введите элементы списка через пробел: ");

        Console.WriteLine($"Исходный список: {string.Join(" ", list)}");
        CollectionTasks.KeepFirstOccurrences(list);
        Console.WriteLine($"Результат:       {string.Join(" ", list)}");
    }

    private static void RunTask2()
    {
        var list = new LinkedList<int>(ReadIntList("Введите элементы списка через пробел: "));
        int value = ReadInt("Введите значение E: ", int.MinValue, int.MaxValue);

        Console.WriteLine($"Исходный список: {string.Join(" ", list)}");
        CollectionTasks.SwapUnequalNeighbors(list, value);
        Console.WriteLine($"Результат:       {string.Join(" ", list)}");
    }

    private static void RunTask3()
    {
        HashSet<string> languages = ReadWordSet("Перечень языков (через пробел или запятую): ", allowEmpty: false);
        int workerCount = ReadInt("Количество работников: ", 1, 1000);
        var workers = new List<HashSet<string>>(workerCount);

        for (int i = 1; i <= workerCount; i++)
        {
            while (true)
            {
                HashSet<string> known = ReadWordSet(
                    $"Языки работника {i} (пустая строка — не знает ни одного): ",
                    allowEmpty: true);

                if (known.IsSubsetOf(languages))
                {
                    workers.Add(known);
                    break;
                }

                Console.WriteLine("Среди введённых языков есть отсутствующие в перечне. Повторите ввод.");
            }
        }

        var (byAll, byAtLeastOne, byNone) = CollectionTasks.AnalyzeLanguages(languages, workers);

        PrintSet("Знает каждый работник", byAll);
        PrintSet("Знает хотя бы один работник", byAtLeastOne);
        PrintSet("Не знает никто", byNone);
    }

    private static void RunTask4()
    {
        Console.Write($"Путь к текстовому файлу (Enter — {TextFilePath}): ");
        string? input = Console.ReadLine();
        string path = string.IsNullOrWhiteSpace(input) ? TextFilePath : input.Trim();

        if (!File.Exists(path))
        {
            CollectionTasks.CreateSampleTextFile(path);
            Console.WriteLine($"Файл не найден, создан пример: {path}");
        }

        HashSet<char> letters = CollectionTasks.GetWordFirstLettersFromFile(path);
        IEnumerable<string> sorted = letters
            .Select(letter => letter.ToString())
            .OrderBy(letter => letter, StringComparer.Create(RussianCulture, ignoreCase: true));

        Console.WriteLine(letters.Count == 0
            ? "В тексте нет слов."
            : $"Слова начинаются с букв: {string.Join(", ", sorted)}");
    }

    private static void RunTask5()
    {
        Console.WriteLine("Заполнение исходного файла:");
        Console.WriteLine("1. Ввести данные вручную");
        Console.WriteLine("2. Создать готовый пример");
        Console.WriteLine("3. Использовать существующий файл");
        Console.Write("Выбор: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                CollectionTasks.CreateStudentsFile(StudentsFilePath, ReadStudents());
                break;
            case "2":
                CollectionTasks.CreateSampleStudentsFile(StudentsFilePath);
                break;
            case "3":
                break;
            default:
                Console.WriteLine("Неизвестный пункт меню.");
                return;
        }

        Console.WriteLine($"Файл: {Path.GetFullPath(StudentsFilePath)}");
        Console.WriteLine("Результат:");
        Console.WriteLine(CollectionTasks.FindBestStudents(StudentsFilePath));
    }

    private static List<string> ReadStudents()
    {
        int count = ReadInt("Количество учеников N (от 1 до 1000): ", 1, 1000);
        var students = new List<string>(count);

        for (int i = 1; i <= count; i++)
        {
            while (true)
            {
                Console.Write($"Ученик {i} (Фамилия Имя Школа Балл): ");
                string line = (Console.ReadLine() ?? string.Empty).Trim();

                if (CollectionTasks.IsValidStudentLine(line))
                {
                    students.Add(line);
                    break;
                }

                Console.WriteLine(
                    $"Неверный формат. Фамилия и имя — до {CollectionTasks.MaxNameLength} символов, школа — 1..99, балл — 1..100.");
            }
        }

        return students;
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

    private static List<int> ReadIntList(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string[] parts = (Console.ReadLine() ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var result = new List<int>(parts.Length);
            bool isValid = parts.Length > 0;

            foreach (string part in parts)
            {
                if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                {
                    isValid = false;
                    break;
                }

                result.Add(value);
            }

            if (isValid)
            {
                return result;
            }

            Console.WriteLine("Введите хотя бы одно целое число; числа разделяйте пробелами.");
        }
    }

    private static HashSet<string> ReadWordSet(string prompt, bool allowEmpty)
    {
        while (true)
        {
            Console.Write(prompt);

            string[] words = (Console.ReadLine() ?? string.Empty)
                .Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length > 0 || allowEmpty)
            {
                return new HashSet<string>(words, StringComparer.OrdinalIgnoreCase);
            }

            Console.WriteLine("Перечень не должен быть пустым.");
        }
    }

    private static void PrintSet(string title, HashSet<string> set)
    {
        string content = set.Count == 0
            ? "(нет)"
            : string.Join(", ", set.OrderBy(item => item, StringComparer.Create(RussianCulture, ignoreCase: true)));

        Console.WriteLine($"{title}: {content}");
    }
}
