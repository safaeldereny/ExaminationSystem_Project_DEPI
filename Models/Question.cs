using ExaminationSystem.Models;
using System;
using System.Collections.Generic;

namespace ExaminationSystem
{
    public abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; } 
        public AnswerList Answers { get; set; } 
        public int StudentAnswerId { get; set; } 

        public Question(string header, string body, int marks)
        {
            Header = header;
            Body = body;
            Marks = marks;
            Answers = new AnswerList();
        }

        public virtual void ShowQuestion()
        {
            Console.WriteLine($"{Header}: {Body}");
            foreach (var ans in Answers)
            {
                Console.WriteLine(ans);
            }
        }
        public abstract bool CheckAnswer();
    }
}
