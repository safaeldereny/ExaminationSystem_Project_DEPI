using ExaminationSystem.Models;
using System;

namespace ExaminationSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your name: ");
            string studentName = Console.ReadLine();
            Student student = new Student { Name = studentName };

            Subject subject = new Subject();
            subject.Students.Add(student);

            Exam exam;

            Console.WriteLine("Choose Exam Type:");
            Console.WriteLine("1. Practice Exam");
            Console.WriteLine("2. Final Exam");

            int choice = int.Parse(Console.ReadLine());
            if (choice == 1)
                exam = new PracticeExam();
            else
                exam = new FinalExam();

            subject.SubscribeStudents(exam);

            exam.ChangeMode(ExamMode.Starting);

            AddQuestions(exam, choice);

            int grade = exam.ShowExam();
            Console.WriteLine($"Your Final Grade = {grade}");

            exam.ChangeMode(ExamMode.Finished);

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static void AddQuestions(Exam exam, int type)
        {
            if (type == 1) 
            {
                TrueFalseQuestion q1 = new TrueFalseQuestion("P-Q1", "C# supports multiple inheritance?", 5, false);
                ChooseOneQuestion q2 = new ChooseOneQuestion("P-Q2", "Which keyword is used to inherit a class in C#?", 5);
                q2.Answers.Add(new Answer { Id = 1, Text = "extends" });
                q2.Answers.Add(new Answer { Id = 2, Text = "inherit" });
                q2.Answers.Add(new Answer { Id = 3, Text = "base" });
                q2.CorrectAnswerId = 3;
                ChooseAllQuestion q3 = new ChooseAllQuestion("P-Q3", "Select all value types in C#", 10);
                q3.Answers.Add(new Answer { Id = 1, Text = "int" });
                q3.Answers.Add(new Answer { Id = 2, Text = "string" });
                q3.Answers.Add(new Answer { Id = 3, Text = "float" });
                q3.CorrectAnswerIds.Add(1);
                q3.CorrectAnswerIds.Add(3);

                exam.AddQuestion(q1);
                exam.AddQuestion(q2);
                exam.AddQuestion(q3);
            }
            else 
            {
                TrueFalseQuestion q1 = new TrueFalseQuestion("F-Q1", "Interface can contain fields in C#?", 5, false);
                ChooseOneQuestion q2 = new ChooseOneQuestion("F-Q2", "Which of these is a reference type?", 5);
                q2.Answers.Add(new Answer { Id = 1, Text = "int" });
                q2.Answers.Add(new Answer { Id = 2, Text = "class" });
                q2.Answers.Add(new Answer { Id = 3, Text = "float" });
                q2.CorrectAnswerId = 2;
                ChooseAllQuestion q3 = new ChooseAllQuestion("F-Q3", "Select all loops available in C#", 10);
                q3.Answers.Add(new Answer { Id = 1, Text = "for" });
                q3.Answers.Add(new Answer { Id = 2, Text = "while" });
                q3.Answers.Add(new Answer { Id = 3, Text = "repeat" });
                q3.CorrectAnswerIds.Add(1);
                q3.CorrectAnswerIds.Add(2);

                exam.AddQuestion(q1);
                exam.AddQuestion(q2);
                exam.AddQuestion(q3);
            }
        }
    }
}