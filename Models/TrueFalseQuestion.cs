using ExaminationSystem.Models;
using System;

namespace ExaminationSystem
{
    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public TrueFalseQuestion(string header, string body, int marks, bool correctAnswer)
            : base(header, body, marks)
        {
            CorrectAnswer = correctAnswer;
            Answers.Add(new Answer { Id = 1, Text = "True" });
            Answers.Add(new Answer { Id = 2, Text = "False" });
        }

        public override void ShowQuestion()
        {
            base.ShowQuestion();
            Console.Write("Enter your answer (1 or 2): ");
            StudentAnswerId = int.Parse(Console.ReadLine());
        }

        public override bool CheckAnswer()
        {
            return (CorrectAnswer && StudentAnswerId == 1) || (!CorrectAnswer && StudentAnswerId == 2);
        }
    }
}