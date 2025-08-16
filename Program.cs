using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Student_Grade_Ledger__Weighted_
{

   class Student
    {

        public string Name { get; }
        private List<double> QuizScores { get; }
        private List<double> ExamScores { get; }
        private List<double> ProjectScores { get; }

        private const double QuizWeight = 0.30;
        private const double ExamWeight = 0.50;
        private const double ProjectWeight = 0.20;
        private const double PassingThreshold = 60.0;

        public Student(string name, List<double> quizScores, List<double> examScores, List<double> projectScores)
        {
            Name = name;
            QuizScores = quizScores;
            ExamScores = examScores;
            ProjectScores = projectScores;
        }
        public double FinalGrade()
        {
            double quizAverage = QuizScores.Average();
            double examAverage = ExamScores.Average();
            double projectAverage = ProjectScores.Average();

            return (quizAverage * QuizWeight) + (examAverage * ExamWeight) + (projectAverage * ProjectWeight);
        }
        public string LetterGrade()
        {
            double finalGrade = FinalGrade();
            if (finalGrade >= 90) return "A";
            else if (finalGrade >= 80) return "B";
            else if (finalGrade >= 70) return "C";
            else if (finalGrade >= 60) return "D";
            else return "F";
        }
    }
    internal class Program
    {            
        static void Main(string[] args)
        {
            Console.Write("Enter the number of students: ");
            int numberOfStudents = int.Parse(Console.ReadLine());
            List<Student> students = new List<Student>();

            for (int i = 0; i < numberOfStudents; i++)
            {
                Console.Write($"Enter the name of student {i + 1}: ");
                string name = Console.ReadLine();

                List<double> quizScores = GetScores("quiz");
                List<double> examScores = GetScores("exam");
                List<double> projectScores = GetScores("project");

                students.Add(new Student(name, quizScores, examScores, projectScores));
            }

            DisplayTopStudents(students);
            DisplayFailingStudents(students);
        }
        static List<double> GetScores(string type)
        {
            List<double> scores = new List<double>();
            Console.Write($"Enter the number of {type} scores: ");
            int count = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                double score;
                while (true)
                {
                    Console.Write($"Enter {type} score {i + 1}: ");
                    string input = Console.ReadLine();
                    if (double.TryParse(input, out score) && score >= 0 && score <= 100)
                    {
                        scores.Add(score);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid score. Please enter a number between 0 and 100.");
                    }
                }
            }
            return scores;
        }
        static void DisplayTopStudents(List<Student> students)
        {
            var topStudents = students.OrderByDescending(s => s.FinalGrade()).Take(3);
            Console.WriteLine("\nTop 3 Students:");
            foreach (var student in topStudents)
            {
                Console.WriteLine($"{student.Name}: {student.FinalGrade():F2} ({student.LetterGrade()})");
            }
        }
        static void DisplayFailingStudents(List<Student> students)
        {
            var failingStudents = students.Where(s => s.FinalGrade() < 60);
            Console.WriteLine("\nStudents Below Passing Threshold:");
            foreach (var student in failingStudents)
            {
                Console.WriteLine($"{student.Name}: {student.FinalGrade():F2} ({student.LetterGrade()})");
            }
        }
    }
}
