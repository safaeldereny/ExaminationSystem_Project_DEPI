using System;
using System.Collections.Generic;

namespace ExaminationSystem
{
    public abstract class Exam
    {
        public List<Question> Questions { get; set; } = new List<Question>();

        public virtual int ShowExam()
        {
            int totalGrade = 0;
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                if (q.CheckAnswer())
                    totalGrade += q.Marks;
            }
            return totalGrade;
        }

        public void AddQuestion(Question q)
        {
            Questions.Add(q);
        }
    }
}