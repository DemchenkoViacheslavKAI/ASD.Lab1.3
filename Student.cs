using System;

namespace Lab_1_3;

/// <summary>
/// Представляє студента для зберігання у бінарному дереві.
/// </summary>
public sealed class Student
{
    /// <summary>
    /// Прізвище студента.
    /// </summary>
    public string LastName { get; }

    /// <summary>
    /// Ім'я студента.
    /// </summary>
    public string FirstName { get; }

    /// <summary>
    /// Ріст студента у сантиметрах.
    /// </summary>
    public int HeightCm { get; }

    /// <summary>
    /// Маса студента у кілограмах.
    /// </summary>
    public double WeightKg { get; }

    /// <summary>
    /// Номер студентського квитка.
    /// </summary>
    public string StudentCardNumber { get; }

    /// <summary>
    /// Ідеальна маса за формулою варіанта: Ріст - 110 = Маса.
    /// </summary>
    public double IdealWeightKg => HeightCm - 110;

    /// <summary>
    /// Конструктор класу студента з валідацією.
    /// </summary>
    /// <param name="lastName">Прізвище студента.</param>
    /// <param name="firstName">Ім'я студента.</param>
    /// <param name="heightCm">Ріст у сантиметрах.</param>
    /// <param name="weightKg">Маса у кілограмах.</param>
    /// <param name="studentCardNumber">Номер студентського квитка.</param>
    public Student(string lastName, string firstName, int heightCm, double weightKg, string studentCardNumber)
    {
        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("Прізвище не може бути порожнім.", nameof(lastName));
        }

        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("Ім'я не може бути порожнім.", nameof(firstName));
        }

        if (heightCm <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(heightCm), "Ріст має бути додатнім.");
        }

        if (weightKg <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Маса має бути додатньою.");
        }

        if (string.IsNullOrWhiteSpace(studentCardNumber))
        {
            throw new ArgumentException("Номер студентського квитка не може бути порожнім.", nameof(studentCardNumber));
        }

        LastName = lastName.Trim();
        FirstName = firstName.Trim();
        HeightCm = heightCm;
        WeightKg = weightKg;
        StudentCardNumber = studentCardNumber.Trim();
    }

    /// <summary>
    /// Визначає, чи має студент ідеальну масу за критерієм варіанта.
    /// </summary>
    /// <returns>true, якщо маса відповідає формулі Ріст - 110 = Маса.</returns>
    public bool HasIdealBodyWeight()
    {
        return Math.Abs(WeightKg - IdealWeightKg) < 0.0001;
    }

    /// <summary>
    /// Повертає коротке строкове представлення студента.
    /// </summary>
    /// <returns>Рядок з основною інформацією про студента.</returns>
    public override string ToString()
    {
        return $"{LastName} {FirstName}, {HeightCm} см, {WeightKg:F1} кг, квиток: {StudentCardNumber}";
    }

    /// <summary>
    /// Порівнює студентів за номером студентського квитка.
    /// </summary>
    /// <param name="obj">Об'єкт для порівняння.</param>
    /// <returns>true, якщо номери студентських квитків збігаються.</returns>
    public override bool Equals(object? obj)
    {
        return obj is Student other &&
               string.Equals(StudentCardNumber, other.StudentCardNumber, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Повертає хеш-код студента.
    /// </summary>
    /// <returns>Хеш-код за номером студентського квитка.</returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(StudentCardNumber.ToUpperInvariant());
    }
}
