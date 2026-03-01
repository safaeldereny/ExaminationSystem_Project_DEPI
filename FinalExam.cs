using System;

namespace ExaminationSystem
{
    public class FinalExam : Exam
    {
        public override int ShowExam()
        {
            int total = 0;
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                total += q.CheckAnswer() ? q.Marks : 0;
            }
            return total;
        }
        public FinalExam() { }
    }
}