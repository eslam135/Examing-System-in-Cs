using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    public class ChooseOneQuestion : Question
    {
        public List<string> Options { get; }
        public int CorrectIndex { get; }

        public ChooseOneQuestion(string header, string body, int marks,
                                 List<string> options, int correctIndex)
            : base(header, body, marks)
        {
            Options = options;
            CorrectIndex = correctIndex;
        }

        public override void Display()
        {
            Console.WriteLine(Body);
            for (int i = 0; i < Options.Count; i++)
                Console.WriteLine($"{i + 1}. {Options[i]}");
        }

        public override bool CheckAnswer(AnswerList answers)
        {
            return answers.SelectedIndices.Contains(CorrectIndex);
        }
        public override void ShowCorrectAnswer()
        {
            Console.WriteLine($"Correct Answer: {Options[CorrectIndex]}");
        }

    }

}
