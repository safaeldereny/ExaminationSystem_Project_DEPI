using System;

namespace ExaminationSystem
{
    public class Student
    {
        public string Name { get; set; }

        public void ReceiveNotification(string message)
        {
            Console.WriteLine($"Student {Name}, {message}");
        }
    }
}