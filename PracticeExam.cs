using System;

namespace ExaminationSystem
{
    public class PracticeExam : Exam
    {
        public override int ShowExam()
        {
            int total = 0;
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                if (q.CheckAnswer())
                {
                    Console.WriteLine("Correct ✔");
                    total += q.Marks;
                }
                else
                {
                    Console.WriteLine("Wrong ✘");
                }
            }
            return total;
        }
        public PracticeExam() { }
    }
}