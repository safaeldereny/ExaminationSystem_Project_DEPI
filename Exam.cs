using System;
using System.Collections.Generic;
using ExaminationSystem.Models;

namespace ExaminationSystem
{
    public delegate void ExamStatusHandler(string message);

    public enum ExamMode
    {
        Queued,
        Starting,
        Finished
    }

    public abstract class Exam
    {
        public List<Question> Questions { get; set; } = new List<Question>();

        public event ExamStatusHandler OnExamStatusChanged;

        public ExamMode Mode { get; set; }

        public void ChangeMode(ExamMode newMode)
        {
            Mode = newMode;
            if (Mode == ExamMode.Starting)
                OnExamStatusChanged?.Invoke("The exam has started!");
            else if (Mode == ExamMode.Finished)
                OnExamStatusChanged?.Invoke("The exam has finished!");
        }

        public void AddQuestion(Question q)
        {
            Questions.Add(q);
        }

        public virtual int ShowExam()
        {
            int total = 0;
            foreach (var q in Questions)
            {
                q.ShowQuestion();
                if (q.CheckAnswer())
                    total += q.Marks;
            }
            return total;
        }
    }
}