using System;
using static System.Formats.Asn1.AsnWriter;

namespace Assignment05
{
    [cite_start]// Part 1: Enums - تعريف أيام الأسبوع [cite: 10]
    enum DayOfWeek { Saturday, Sunday, Monday, Tuesday, Wednesday, Thursday, Friday }

    [cite_start]// Part 4: Mini Student Grade Manager - تعريف التقديرات [cite: 65]
    enum Grade { A, B, C, D, F }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Part 1: Day of the Week ===");
            SolveDayOfWeek();

            Console.WriteLine("\n=== Part 2: Array Statistics ===");
            SolveArrayStatistics();

            Console.WriteLine("\n=== Part 2: Student Grades Matrix ===");
            SolveGradesMatrix();

            Console.WriteLine("\n=== Part 3: Basic Calculator ===");
            SolveCalculator();

            Console.WriteLine("\n=== Part 3: Circle Calculator ===");
            SolveCircle();

            Console.WriteLine("\n=== Part 4: Student Grade Manager ===");
            SolveGradeManager();
        }

        // --- Part 1: Enums ---
        static void SolveDayOfWeek()
        {
            [cite_start] Console.Write("Enter a day number (0-6): "); [cite: 12]
            if (int.TryParse(Console.ReadLine(), out int dayNum) && dayNum >= 0 && dayNum <= 6)
            {
                [cite_start] DayOfWeek day = (DayOfWeek)dayNum; [cite: 13]
                Console.WriteLine($"Day: {day}");

                [cite_start] switch (day)[cite: 14]
                {
                    case DayOfWeek.Friday:
                    case DayOfWeek.Saturday:
                        [cite_start] Console.WriteLine("It's the Weekend"); [cite: 18]
                        break;
                    default:
                        [cite_start] Console.WriteLine("It's a Workday"); [cite: 21]
                        break;
                }
            }
        }

        // --- Part 2: Arrays (Q1) ---
        static void SolveArrayStatistics()
        {
            [cite_start] Console.Write("Enter array size: "); [cite: 26, 30]
            int size = int.Parse(Console.ReadLine());
            int[] numbers = new int[size];

            for (int i = 0; i < size; i++)
            {
                [cite_start] Console.Write($"Enter element [{i}]: "); [cite: 26, 32]
                numbers[i] = int.Parse(Console.ReadLine());
            }

            int sum = 0;
            int max = numbers[0];
            int min = numbers[0];

            [cite_start] for (int i = 0; i < numbers.Length; i++) [cite: 28]
            {
                sum += numbers[i];
                if (numbers[i] > max) max = numbers[i];
                if (numbers[i] < min) min = numbers[i];
            }

            [cite_start] Console.WriteLine($"Sum = {sum}"); [cite: 37]
            [cite_start] Console.WriteLine($"Average = {(double)sum / size}"); [cite: 39]
            [cite_start] Console.WriteLine($"Max = {max}"); [cite: 40]
            [cite_start] Console.WriteLine($"Min = {min}"); [cite: 43]
            Console.Write("Reverse = ");
            [cite_start] for (int i = size - 1; i >= 0; i--) [cite: 44]
            {
                Console.Write(numbers[i] + (i == 0 ? "" : ", "));
            }
            Console.WriteLine();
        }

        // --- Part 2: Arrays (Q2) ---
        static void SolveGradesMatrix()
        {
            [cite_start] double[,] grades = new double[3, 4]; [cite: 47, 48]
            double totalClassSum = 0;

            for (int i = 0; i < 3; i++)
            {
                double studentSum = 0;
                for (int j = 0; j < 4; j++)
                {
                    Console.Write($"Enter Student {i + 1} Subject {j + 1} Grade: ");
                    grades[i, j] = double.Parse(Console.ReadLine());
                    studentSum += grades[i, j];
                }
                [cite_start] Console.WriteLine($"Student {i + 1} Average: {studentSum / 4}"); [cite: 49]
                totalClassSum += studentSum;
            }
            [cite_start] Console.WriteLine($"Overall Class Average: {totalClassSum / 12}"); [cite: 50]
        }

        // --- Part 3: Functions (Q1) ---
        static void SolveCalculator()
        {
            Console.Write("Enter first number: ");
            double n1 = double.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            double n2 = double.Parse(Console.ReadLine());
            [cite_start] Console.Write("Enter operation (+, -, *, /): "); [cite: 55]
            char op = Console.ReadKey().KeyChar;
            Console.WriteLine();

            switch (op)
            {
                case '+': Console.WriteLine($"Result: {Add(n1, n2)}"); break;
                case '-': Console.WriteLine($"Result: {Subtract(n1, n2)}"); break;
                case '*': Console.WriteLine($"Result: {Multiply(n1, n2)}"); break;
                case '/': Console.WriteLine($"Result: {Divide(n1, n2)}"); break;
            }
        }

        [cite_start] static double Add(double a, double b) => a + b; [cite: 53]
        [cite_start] static double Subtract(double a, double b) => a - b; [cite: 53]
        [cite_start] static double Multiply(double a, double b) => a * b; [cite: 53]
        [cite_start] static double Divide(double a, double b) => b != 0 ? a / b : 0; [cite: 56]

        // --- Part 3: Functions (Q2) ---
        static void SolveCircle()
        {
            Console.Write("Enter circle radius: ");
            double r = double.Parse(Console.ReadLine());
            [cite_start] CalculateCircle(r, out double area, out double circumference); [cite: 60]
            Console.WriteLine($"Area: {area:F2}, Circumference: {circumference:F2}");
        }

        [cite_start] static void CalculateCircle(double radius, out double area, out double circumference) [cite: 58, 59]
        {
            area = Math.PI* Math.Pow(radius, 2);
        circumference = 2 * Math.PI* radius;
        }

        // --- Part 4: Mini Student Grade Manager ---
        static void SolveGradeManager()
        {
            [cite_start] int[] scores = new int[5]; [cite: 66]
            for (int i = 0; i < 5; i++)
            {
                [cite_start] Console.Write($"Enter score for Student {i + 1}: "); [cite: 73, 77]
                scores[i] = int.Parse(Console.ReadLine());
            }

            [cite_start] Console.WriteLine("\n--- Report ---"); [cite: 83]
            foreach (var score in scores)
            {
                [cite_start] Console.WriteLine($"Score: {score} -> Grade: {ToGetGrade(score)}"); [cite: 74, 84]
            }

            [cite_start] GetMinMax(scores, out int min, out int max); [cite: 71]
            [cite_start] Console.WriteLine($"Average: {CalculateAverage(scores)}"); [cite: 75, 92]
            [cite_start] Console.WriteLine($"Highest Score: {max}"); [cite: 93]
            Console.WriteLine($"Lowest Score: {min}");
        }

        [cite_start] static Grade ToGetGrade(int score) [cite: 68]
        {
            [cite_start]if (score >= 90) return Grade.A; [cite: 68]
    [cite_start]if (score >= 80) return Grade.B; [cite: 69]
    [cite_start]if (score >= 70) return Grade.C; [cite: 69]
    [cite_start]if (score >= 60) return Grade.D; [cite: 69]
    [cite_start]return Grade.F; [cite: 69]
}

[cite_start] static double CalculateAverage(int[] scores) [cite: 70]
{
    double sum = 0;
    foreach (int s in scores) sum += s;
    return sum / scores.Length;
}

[cite_start] static void GetMinMax(int[] scores, out int min, out int max) [cite: 71]
{
    min = max = scores[0];
    foreach (int s in scores)
    {
        if (s < min) min = s;
        if (s > max) max = s;
    }
}
    }
}