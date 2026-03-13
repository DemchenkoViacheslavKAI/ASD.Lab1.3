using System;
using System.Collections.Generic;

namespace Lab_1_3;

/// <summary>
/// Бінарне дерево пошуку для зберігання об'єктів Student.
/// Ключ упорядкування: номер студентського квитка.
/// </summary>
public sealed class StudentBinarySearchTree
{
    /// <summary>
    /// Вузол бінарного дерева.
    /// </summary>
    private sealed class Node
    {
        /// <summary>
        /// Дані студента.
        /// </summary>
        public Student Value { get; set; }

        /// <summary>
        /// Лівий нащадок.
        /// </summary>
        public Node? Left { get; set; }

        /// <summary>
        /// Правий нащадок.
        /// </summary>
        public Node? Right { get; set; }

        /// <summary>
        /// Ініціалізує вузол дерева.
        /// </summary>
        /// <param name="value">Студент для вузла.</param>
        public Node(Student value)
        {
            Value = value;
        }
    }

    private Node? root;

    /// <summary>
    /// Кількість елементів у дереві.
    /// </summary>
    public int Count { get; private set; }

    /// <summary>
    /// Додає студента у дерево або оновлює наявний вузол з тим самим квитком.
    /// </summary>
    /// <param name="student">Студент для додавання.</param>
    public void Insert(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);

        root = InsertInternal(root, student);
    }

    /// <summary>
    /// Повертає елементи дерева у послідовному (in-order) обході.
    /// </summary>
    /// <returns>Список студентів у відсортованому порядку за номером квитка.</returns>
    public List<Student> TraverseSequential()
    {
        var students = new List<Student>();
        TraverseSequentialInternal(root, students);
        return students;
    }

    /// <summary>
    /// Знаходить усіх студентів з ідеальною масою тіла за формулою Ріст - 110 = Маса.
    /// </summary>
    /// <returns>Список знайдених студентів.</returns>
    public List<Student> FindStudentsWithIdealBodyWeight()
    {
        var students = new List<Student>();
        FindByPredicateInternal(root, student => student.HasIdealBodyWeight(), students);
        return students;
    }

    /// <summary>
    /// Видаляє з дерева всіх студентів з ідеальною масою тіла.
    /// </summary>
    /// <returns>Кількість видалених вузлів.</returns>
    public int DeleteStudentsWithIdealBodyWeight()
    {
        List<string> cardNumbers = new();
        CollectCardNumbersByPredicate(root, student => student.HasIdealBodyWeight(), cardNumbers);

        int removedCount = 0;
        foreach (string cardNumber in cardNumbers)
        {
            if (DeleteByCardNumber(cardNumber))
            {
                removedCount++;
            }
        }

        return removedCount;
    }

    /// <summary>
    /// Обчислює висоту дерева.
    /// </summary>
    /// <returns>Висота дерева (0 для порожнього дерева).</returns>
    public int GetHeight()
    {
        return GetHeightInternal(root);
    }

    /// <summary>
    /// Видаляє вузол за номером студентського квитка.
    /// </summary>
    /// <param name="studentCardNumber">Номер студентського квитка.</param>
    /// <returns>true, якщо вузол видалено.</returns>
    public bool DeleteByCardNumber(string studentCardNumber)
    {
        if (string.IsNullOrWhiteSpace(studentCardNumber))
        {
            throw new ArgumentException("Номер студентського квитка не може бути порожнім.", nameof(studentCardNumber));
        }

        bool wasDeleted = false;
        root = DeleteInternal(root, studentCardNumber.Trim(), ref wasDeleted);

        if (wasDeleted)
        {
            Count--;
        }

        return wasDeleted;
    }

    private Node InsertInternal(Node? current, Student student)
    {
        if (current is null)
        {
            Count++;
            return new Node(student);
        }

        int compareResult = CompareCardNumbers(student.StudentCardNumber, current.Value.StudentCardNumber);
        if (compareResult < 0)
        {
            current.Left = InsertInternal(current.Left, student);
            return current;
        }

        if (compareResult > 0)
        {
            current.Right = InsertInternal(current.Right, student);
            return current;
        }

        current.Value = student;
        return current;
    }

    private static void TraverseSequentialInternal(Node? node, List<Student> students)
    {
        if (node is null)
        {
            return;
        }

        TraverseSequentialInternal(node.Left, students);
        students.Add(node.Value);
        TraverseSequentialInternal(node.Right, students);
    }

    private static void FindByPredicateInternal(Node? node, Predicate<Student> predicate, List<Student> students)
    {
        if (node is null)
        {
            return;
        }

        FindByPredicateInternal(node.Left, predicate, students);

        if (predicate(node.Value))
        {
            students.Add(node.Value);
        }

        FindByPredicateInternal(node.Right, predicate, students);
    }

    private static void CollectCardNumbersByPredicate(Node? node, Predicate<Student> predicate, List<string> cardNumbers)
    {
        if (node is null)
        {
            return;
        }

        CollectCardNumbersByPredicate(node.Left, predicate, cardNumbers);

        if (predicate(node.Value))
        {
            cardNumbers.Add(node.Value.StudentCardNumber);
        }

        CollectCardNumbersByPredicate(node.Right, predicate, cardNumbers);
    }

    private static int GetHeightInternal(Node? node)
    {
        if (node is null)
        {
            return 0;
        }

        int leftHeight = GetHeightInternal(node.Left);
        int rightHeight = GetHeightInternal(node.Right);
        return Math.Max(leftHeight, rightHeight) + 1;
    }

    private Node? DeleteInternal(Node? node, string cardNumber, ref bool wasDeleted)
    {
        if (node is null)
        {
            return null;
        }

        int compareResult = CompareCardNumbers(cardNumber, node.Value.StudentCardNumber);
        if (compareResult < 0)
        {
            node.Left = DeleteInternal(node.Left, cardNumber, ref wasDeleted);
            return node;
        }

        if (compareResult > 0)
        {
            node.Right = DeleteInternal(node.Right, cardNumber, ref wasDeleted);
            return node;
        }

        wasDeleted = true;

        if (node.Left is null)
        {
            return node.Right;
        }

        if (node.Right is null)
        {
            return node.Left;
        }

        Node successor = GetMinNode(node.Right);
        node.Value = successor.Value;

        bool ignoredFlag = false;
        node.Right = DeleteInternal(node.Right, successor.Value.StudentCardNumber, ref ignoredFlag);
        return node;
    }

    private static Node GetMinNode(Node node)
    {
        Node current = node;
        while (current.Left is not null)
        {
            current = current.Left;
        }

        return current;
    }

    private static int CompareCardNumbers(string left, string right)
    {
        return string.Compare(left, right, StringComparison.OrdinalIgnoreCase);
    }
}
