using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Lab4.Collections;

/// <summary>
/// Решения заданий 1–5 лабораторной работы №4 (вариант 14).
/// </summary>
public static class CollectionTasks
{
    /// <summary>
    /// Максимальная длина фамилии и имени ученика.
    /// </summary>
    public const int MaxNameLength = 20;

    private const int TargetSchool = 50;
    private const int MinTargetSchoolStudents = 5;

    private static readonly UTF8Encoding Utf8WithoutBom = new(false);

    #region Задание 1. List

    /// <summary>
    /// Оставляет в списке только первые вхождения одинаковых элементов.
    /// Порядок оставшихся элементов сохраняется.
    /// </summary>
    /// <typeparam name="T">Тип элементов списка.</typeparam>
    /// <param name="list">Изменяемый список.</param>
    public static void KeepFirstOccurrences<T>(List<T> list)
    {
        ArgumentNullException.ThrowIfNull(list);

        var seen = new HashSet<T>();

        // RemoveAll вызывает предикат по порядку, поэтому Add вернёт false
        // только для повторных вхождений.
        list.RemoveAll(item => !seen.Add(item));
    }

    #endregion

    #region Задание 2. LinkedList

    /// <summary>
    /// Для каждого элемента со значением <paramref name="value"/>, у которого есть
    /// оба «соседа» и они не равны, меняет значения соседей местами.
    /// Элементы обрабатываются слева направо, каждый следующий — с учётом
    /// уже выполненных перестановок.
    /// </summary>
    /// <typeparam name="T">Тип элементов списка.</typeparam>
    /// <param name="list">Изменяемый двусвязный список.</param>
    /// <param name="value">Значение элемента E.</param>
    public static void SwapUnequalNeighbors<T>(LinkedList<T> list, T value)
    {
        ArgumentNullException.ThrowIfNull(list);

        var comparer = EqualityComparer<T>.Default;

        for (LinkedListNode<T>? node = list.First; node is not null; node = node.Next)
        {
            if (!comparer.Equals(node.Value, value))
            {
                continue;
            }

            LinkedListNode<T>? previous = node.Previous;
            LinkedListNode<T>? next = node.Next;

            if (previous is null || next is null || comparer.Equals(previous.Value, next.Value))
            {
                continue;
            }

            (previous.Value, next.Value) = (next.Value, previous.Value);
        }
    }

    #endregion

    #region Задание 3. HashSet (языки)

    /// <summary>
    /// Определяет языки, которые знает каждый работник, хотя бы один работник
    /// и ни один работник.
    /// </summary>
    /// <param name="languages">Перечень иностранных языков.</param>
    /// <param name="workers">Наборы языков, которые знает каждый работник.</param>
    /// <returns>Кортеж из трёх множеств языков.</returns>
    public static (HashSet<string> KnownByAll, HashSet<string> KnownByAtLeastOne, HashSet<string> KnownByNone)
        AnalyzeLanguages(IEnumerable<string> languages, IReadOnlyList<HashSet<string>> workers)
    {
        ArgumentNullException.ThrowIfNull(languages);
        ArgumentNullException.ThrowIfNull(workers);

        if (workers.Count == 0)
        {
            throw new ArgumentException("Должен быть хотя бы один работник.", nameof(workers));
        }

        var comparer = StringComparer.OrdinalIgnoreCase;
        var allLanguages = new HashSet<string>(languages, comparer);

        var knownByAll = new HashSet<string>(allLanguages, comparer);
        var knownByAtLeastOne = new HashSet<string>(comparer);

        foreach (HashSet<string> worker in workers)
        {
            knownByAll.IntersectWith(worker);
            knownByAtLeastOne.UnionWith(worker);
        }

        var knownByNone = new HashSet<string>(allLanguages, comparer);
        knownByNone.ExceptWith(knownByAtLeastOne);

        return (knownByAll, knownByAtLeastOne, knownByNone);
    }

    #endregion

    #region Задание 4. HashSet (первые буквы слов)

    /// <summary>
    /// Возвращает множество букв (в нижнем регистре), с которых начинаются слова текста.
    /// Словом считается непрерывная последовательность букв.
    /// </summary>
    /// <param name="text">Анализируемый текст.</param>
    /// <returns>Множество первых букв слов.</returns>
    public static HashSet<char> GetWordFirstLetters(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var firstLetters = new HashSet<char>();
        bool isInsideWord = false;

        foreach (char symbol in text)
        {
            if (char.IsLetter(symbol))
            {
                if (!isInsideWord)
                {
                    firstLetters.Add(char.ToLowerInvariant(symbol));
                    isInsideWord = true;
                }
            }
            else
            {
                isInsideWord = false;
            }
        }

        return firstLetters;
    }

    /// <summary>
    /// Читает текстовый файл и возвращает множество первых букв слов.
    /// </summary>
    /// <param name="path">Путь к файлу в кодировке UTF-8.</param>
    /// <returns>Множество первых букв слов.</returns>
    public static HashSet<char> GetWordFirstLettersFromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return GetWordFirstLetters(File.ReadAllText(path, Encoding.UTF8));
    }

    /// <summary>
    /// Создаёт текстовый файл с примером русского текста.
    /// </summary>
    /// <param name="path">Путь к создаваемому файлу.</param>
    public static void CreateSampleTextFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        File.WriteAllText(
            path,
            "Съешь ещё этих мягких французских булок, да выпей же чаю. Ёж и яблоко!",
            Utf8WithoutBom);
    }

    #endregion

    #region Задание 5. Dictionary / SortedList

    /// <summary>
    /// Проверяет строку формата «Фамилия Имя Школа Балл».
    /// </summary>
    /// <param name="line">Проверяемая строка.</param>
    /// <returns><see langword="true"/>, если строка корректна.</returns>
    public static bool IsValidStudentLine(string line)
    {
        ArgumentNullException.ThrowIfNull(line);

        return TryParseStudent(line, out _, out _, out _);
    }

    /// <summary>
    /// Заполняет исходный файл данными об учениках.
    /// Формат файла: в первой строке число N, затем N строк «Фамилия Имя Школа Балл».
    /// </summary>
    /// <param name="path">Путь к создаваемому файлу.</param>
    /// <param name="students">Строки с данными об учениках.</param>
    /// <exception cref="FormatException">Одна из строк имеет неверный формат.</exception>
    public static void CreateStudentsFile(string path, IReadOnlyList<string> students)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(students);

        if (students.Count == 0)
        {
            throw new ArgumentException("Список учеников не должен быть пустым.", nameof(students));
        }

        var lines = new List<string>(students.Count + 1)
        {
            students.Count.ToString(CultureInfo.InvariantCulture),
        };

        foreach (string student in students)
        {
            if (!IsValidStudentLine(student))
            {
                throw new FormatException($"Некорректная строка: \"{student}\".");
            }

            lines.Add(student.Trim());
        }

        File.WriteAllLines(path, lines, Utf8WithoutBom);
    }

    /// <summary>
    /// Заполняет исходный файл готовым примером данных.
    /// </summary>
    /// <param name="path">Путь к создаваемому файлу.</param>
    public static void CreateSampleStudentsFile(string path)
    {
        CreateStudentsFile(
            path,
            new[]
            {
                "Иванов Сергей 50 87",
                "Сергеев Иван 50 87",
                "Петров Пётр 12 90",
                "Кузнецова Анна 50 75",
                "Орлов Дмитрий 50 60",
                "Волкова Мария 50 92",
                "Зайцев Илья 50 60",
                "Смирнов Олег 7 99",
            });
    }

    /// <summary>
    /// Определяет двух лучших учеников школы № 50 по правилам задания.
    /// </summary>
    /// <param name="path">Путь к исходному файлу.</param>
    /// <returns>
    /// Фамилии и имена двух лучших (по одной на строке), либо количество учеников
    /// с наибольшим баллом, если их больше двух, либо фамилию и имя единственного
    /// лучшего, если следующий балл набрали несколько человек.
    /// </returns>
    /// <exception cref="FormatException">Файл содержит данные неверного формата.</exception>
    public static string FindBestStudents(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        // Баллы упорядочены по убыванию; значение — ученики с этим баллом.
        var studentsByScore = new SortedList<int, List<string>>(
            Comparer<int>.Create((left, right) => right.CompareTo(left)));

        using var reader = new StreamReader(path, Encoding.UTF8);

        if (!int.TryParse(reader.ReadLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int count)
            || count < 1)
        {
            throw new FormatException("Первая строка файла должна содержать натуральное число N.");
        }

        int targetSchoolStudents = 0;

        for (int i = 1; i <= count; i++)
        {
            string? line = reader.ReadLine();

            if (line is null)
            {
                throw new FormatException($"Ожидалось строк с данными: {count}, найдено: {i - 1}.");
            }

            if (!TryParseStudent(line, out string fullName, out int school, out int score))
            {
                throw new FormatException($"Некорректная строка {i + 1}: \"{line}\".");
            }

            if (school != TargetSchool)
            {
                continue;
            }

            if (!studentsByScore.TryGetValue(score, out List<string>? students))
            {
                students = new List<string>();
                studentsByScore.Add(score, students);
            }

            students.Add(fullName);
            targetSchoolStudents++;
        }

        if (targetSchoolStudents < MinTargetSchoolStudents)
        {
            throw new FormatException(
                $"Информатику должны были сдавать не менее {MinTargetSchoolStudents} учеников школы № {TargetSchool}.");
        }

        List<string> best = studentsByScore.Values[0];

        if (best.Count > 2)
        {
            return best.Count.ToString(CultureInfo.InvariantCulture);
        }

        if (best.Count == 2)
        {
            return string.Join(Environment.NewLine, best);
        }

        // Лучший один; учеников не менее пяти, поэтому следующий балл существует.
        List<string> second = studentsByScore.Values[1];

        return second.Count == 1
            ? string.Join(Environment.NewLine, best[0], second[0])
            : best[0];
    }

    private static bool TryParseStudent(string line, out string fullName, out int school, out int score)
    {
        fullName = string.Empty;
        school = 0;
        score = 0;

        string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 4
            || parts[0].Length > MaxNameLength
            || parts[1].Length > MaxNameLength
            || !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out school)
            || school is < 1 or > 99
            || !int.TryParse(parts[3], NumberStyles.None, CultureInfo.InvariantCulture, out score)
            || score is < 1 or > 100)
        {
            return false;
        }

        fullName = $"{parts[0]} {parts[1]}";
        return true;
    }

    #endregion
}
