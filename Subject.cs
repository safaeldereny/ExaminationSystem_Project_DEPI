using System;
using System.Collections.Generic;

namespace ExaminationSystem
{
    public class Subject
    {
        public List<Student> Students { get; set; } = new List<Student>();

        public void SubscribeStudents(Exam exam)
        {
            foreach (var student in Students)
            {
                exam.OnExamStatusChanged += student.ReceiveNotification;
            }
        }
    }
}