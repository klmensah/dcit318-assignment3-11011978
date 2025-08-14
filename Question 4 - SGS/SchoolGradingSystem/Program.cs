using System;

namespace SchoolGradingSystem
{
    class Student
    {
        public string FullName { get; set; }

        public double AssignmentScore { get; set; }
        public double MidtermScore { get; set; }
        public double FinalExamScore { get; set; }

        public Student(string fullName, double assignmentScore, double midtermScore, double finalExamScore)
        {
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
            AssignmentScore = assignmentScore;
            MidtermScore = midtermScore;
            FinalExamScore = finalExamScore;
        }

        public double CalculateTotalScore()
        {
            return (AssignmentScore * 0.3) + (MidtermScore * 0.3) + (FinalExamScore * 0.4);
        }

        public string GetGrade()
        {
            double totalScore = CalculateTotalScore();

            if (totalScore >= 80) return "A";
            else if (totalScore >= 70) return "B";
            else if (totalScore >= 60) return "C";
            else if (totalScore >= 50) return "D";
            else return "F";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SCHOOL GRADING SYSTEM");
            Console.WriteLine("=====================\n");

            // Names you provided earlier
            string[] studentNames = { "Ama Mensah", "Kwame Owusu", "Akosua Boateng" };

            Student[] students = new Student[studentNames.Length];

            for (int i = 0; i < studentNames.Length; i++)
            {
                Console.WriteLine($"Enter scores for {studentNames[i]}:");

                double assignmentScore = ReadDouble("Assignment Score (0-100): ");
                double midtermScore = ReadDouble("Midterm Score (0-100): ");
                double finalExamScore = ReadDouble("Final Exam Score (0-100): ");

                students[i] = new Student(studentNames[i], assignmentScore, midtermScore, finalExamScore);
                Console.WriteLine();
            }

            Console.WriteLine("\nRESULTS");
            Console.WriteLine("=======================================");
            foreach (var student in students)
            {
                Console.WriteLine($"{student.FullName} - Total Score: {student.CalculateTotalScore():F2} - Grade: {student.GetGrade()}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static double ReadDouble(string prompt)
        {
            double value;
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine(); // Nullable string to avoid CS8600
                if (double.TryParse(input, out value) && value >= 0 && value <= 100)
                {
                    return value;
                }
                Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
            }
        }
    }
}
