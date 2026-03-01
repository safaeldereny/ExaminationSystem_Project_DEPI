using System;

namespace ExaminationSystem
{
    public class ChooseOneQuestion : Question
    {
        public int CorrectAnswerId { get; set; }

        public ChooseOneQuestion(string header, string body, int marks)
            : base(header, body, marks)
        {
        }

        public override void ShowQuestion()
        {
            base.ShowQuestion();
            Console.Write("Enter your answer (number): ");
            StudentAnswerId = int.Parse(Console.ReadLine());
        }

        public override bool CheckAnswer()
        {
            return StudentAnswerId == CorrectAnswerId;
        }
    }
}