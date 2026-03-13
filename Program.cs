using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab_1_3;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        PrintHeader("ЛАБОРАТОРНА РОБОТА 1.3: ДОСЛІДЖЕННЯ НЕЛІНІЙНИХ СТРУКТУР ДАНИХ");
        Console.WriteLine("Варіант: 8");
        Console.WriteLine("Поля класу Student: Прізвище, ім'я, зріст, маса, студентський квиток");
        Console.WriteLine("Обхід дерева: послідовний (in-order)");
        Console.WriteLine("Критерій пошуку/видалення: Ріст - 110 = Маса\n");

        DemonstrateLevel1();
        DemonstrateLevel2();
        DemonstrateLevel3();

        Console.WriteLine("\n════════════════════════════════════════════════════════════════════════════════════");
        Console.WriteLine("К І Н Е Ц Ь");
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
    }

    /// <summary>
    /// Демонструє завдання першого рівня.
    /// </summary>
    private static void DemonstrateLevel1()
    {
        PrintSection("ЗАВДАННЯ ПЕРШОГО РІВНЯ");
        Console.WriteLine("Дії: створення дерева, додавання елементів, вивід у табличному вигляді (послідовний обхід).\n");

        StudentBinarySearchTree tree = BuildDemoTree();
        PrintTreeTable(tree, "ВМІСТ ДЕРЕВА (IN-ORDER)");
    }

    /// <summary>
    /// Демонструє завдання другого рівня.
    /// </summary>
    private static void DemonstrateLevel2()
    {
        PrintSection("ЗАВДАННЯ ДРУГОГО РІВНЯ");
        Console.WriteLine("Дії: пошук вузлів за критерієм «студенти з ідеальною масою тіла».\n");

        StudentBinarySearchTree tree = BuildDemoTree();
        PrintTreeTable(tree, "ВМІСТ ДЕРЕВА (IN-ORDER)");

        List<Student> matchedStudents = tree.FindStudentsWithIdealBodyWeight();
        PrintStudentsTable(matchedStudents, "ЗНАЙДЕНІ СТУДЕНТИ: РІСТ - 110 = МАСА", "✓");
    }

    /// <summary>
    /// Демонструє завдання третього рівня.
    /// </summary>
    private static void DemonstrateLevel3()
    {
        PrintSection("ЗАВДАННЯ ТРЕТЬОГО РІВНЯ");
        Console.WriteLine("Дії: видалення вузлів за критерієм «студенти з ідеальною масою тіла».\n");

        StudentBinarySearchTree tree = BuildDemoTree();
        PrintTreeTable(tree, "ДЕРЕВО ДО ВИДАЛЕННЯ");

        List<Student> matchedStudents = tree.FindStudentsWithIdealBodyWeight();
        PrintStudentsTable(matchedStudents, "БУДУТЬ ВИДАЛЕНІ", "✗");

        int deletedCount = tree.DeleteStudentsWithIdealBodyWeight();
        Console.WriteLine($"Видалено вузлів: {deletedCount}\n");

        PrintTreeTable(tree, "ДЕРЕВО ПІСЛЯ ВИДАЛЕННЯ");
    }

    /// <summary>
    /// Створює демонстраційний набір студентів та додає його у дерево.
    /// </summary>
    /// <returns>Заповнене бінарне дерево.</returns>
    private static StudentBinarySearchTree BuildDemoTree()
    {
        List<Student> students =
        [
            new Student("Петренко", "Олег", 180, 70, "ST-108"),   // Ідеальна маса
            new Student("Іваненко", "Марія", 165, 54, "ST-103"),  // Ні
            new Student("Шевченко", "Анна", 172, 62, "ST-115"),    // Ідеальна маса
            new Student("Коваль", "Ігор", 190, 81, "ST-101"),      // Ні
            new Student("Бондар", "Софія", 160, 50, "ST-110"),     // Ідеальна маса
            new Student("Мельник", "Денис", 176, 67, "ST-107"),    // Ні
            new Student("Ткаченко", "Людмила", 168, 58, "ST-120"), // Ідеальна маса
            new Student("Лисенко", "Артем", 182, 72, "ST-104")     // Ідеальна маса
        ];

        StudentBinarySearchTree tree = new();
        foreach (Student student in students)
        {
            tree.Insert(student);
        }

        return tree;
    }

    /// <summary>
    /// Друкує дерево у табличному вигляді.
    /// </summary>
    /// <param name="tree">Дерево студентів.</param>
    /// <param name="title">Заголовок таблиці.</param>
    private static void PrintTreeTable(StudentBinarySearchTree tree, string title)
    {
        List<Student> students = tree.TraverseSequential();
        PrintStudentsTable(students, title, "•");
        Console.WriteLine($"Кількість вузлів: {tree.Count}");
        Console.WriteLine($"Висота дерева: {tree.GetHeight()}\n");
    }

    /// <summary>
    /// Друкує список студентів у табличному вигляді.
    /// </summary>
    /// <param name="students">Колекція студентів.</param>
    /// <param name="title">Заголовок таблиці.</param>
    /// <param name="mark">Позначка рядка (✓, ✗ тощо).</param>
    private static void PrintStudentsTable(IReadOnlyCollection<Student> students, string title, string mark)
    {
        Console.WriteLine($"╔════════════════════════ {title} ════════════════════════╗");
        Console.WriteLine("║ №  │ Позн. │ Прізвище     │ Ім'я       │ Ріст │ Маса  │ Ід.мас │ Квиток  ║");
        Console.WriteLine("╠════╪═══════╪══════════════╪════════════╪══════╪═══════╪════════╪═════════╣");

        if (students.Count == 0)
        {
            Console.WriteLine("║  - │   -   │ (порожньо)                                               ║");
            Console.WriteLine("╚════╧═══════╧══════════════╧════════════╧══════╧═══════╧════════╧═════════╝\n");
            return;
        }

        int index = 1;
        foreach (Student student in students.OrderBy(s => s.StudentCardNumber, StringComparer.OrdinalIgnoreCase))
        {
            Console.WriteLine(
                $"║ {index,2} │ {mark,5} │ {TrimOrPad(student.LastName, 12)} │ {TrimOrPad(student.FirstName, 10)} │ {student.HeightCm,4} │ {student.WeightKg,5:F1} │ {student.IdealWeightKg,6:F1} │ {TrimOrPad(student.StudentCardNumber, 7)} ║");
            index++;
        }

        Console.WriteLine("╚════╧═══════╧══════════════╧════════════╧══════╧═══════╧════════╧═════════╝\n");
    }

    /// <summary>
    /// Обрізає або доповнює рядок до заданої довжини.
    /// </summary>
    /// <param name="value">Вхідний рядок.</param>
    /// <param name="length">Цільова довжина.</param>
    /// <returns>Рядок фіксованої довжини.</returns>
    private static string TrimOrPad(string value, int length)
    {
        if (value.Length == length)
        {
            return value;
        }

        if (value.Length > length)
        {
            return value[..(length - 1)] + "…";
        }

        return value.PadRight(length);
    }

    /// <summary>
    /// Друкує головний заголовок програми.
    /// </summary>
    /// <param name="title">Текст заголовка.</param>
    private static void PrintHeader(string title)
    {
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
        Console.WriteLine(title);
        Console.WriteLine("════════════════════════════════════════════════════════════════════════════════════");
    }

    /// <summary>
    /// Друкує заголовок секції.
    /// </summary>
    /// <param name="title">Назва секції.</param>
    private static void PrintSection(string title)
    {
        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine($"║ {title.PadRight(80)} ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════╝");
    }
}
