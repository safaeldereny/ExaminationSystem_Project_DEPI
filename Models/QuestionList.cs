using System;
using System.Collections.Generic;
using System.IO;

namespace ExaminationSystem.Models
{
    class QuestionList : List<Question>
    {
        public string FilePath { get; set; }

        public QuestionList(string filePath)
        {
            FilePath = filePath;
        }

        public new void Add(Question question)
        {
            base.Add(question);

            using (StreamWriter writer = new StreamWriter(FilePath, true))
            {
                writer.WriteLine(question.ToString());
                writer.WriteLine("------------------------");
            }
        }
    }
}