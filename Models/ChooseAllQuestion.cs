using ExaminationSystem;
using System;
using System.Collections.Generic;

public class ChooseAllQuestion : Question
{
    public List<int> CorrectAnswerIds { get; set; } = new List<int>();

    public ChooseAllQuestion(string header, string body, int marks)
        : base(header, body, marks)
    {
    }

    public override void ShowQuestion()
    {
        base.ShowQuestion();
        Console.Write("Enter your answers separated by comma (e.g., 1,3): ");
        string input = Console.ReadLine();

        string[] parts = input.Split(',');
        StudentAnswerIds = new List<int>();
        foreach (var p in parts)
        {
            StudentAnswerIds.Add(int.Parse(p.Trim()));
        }
    }

    public override bool CheckAnswer()
    {
        if (StudentAnswerIds.Count != CorrectAnswerIds.Count) return false;

        foreach (int id in CorrectAnswerIds)
        {
            if (!StudentAnswerIds.Contains(id)) return false;
        }

        return true;
    }

  
    public List<int> StudentAnswerIds { get; set; }
}