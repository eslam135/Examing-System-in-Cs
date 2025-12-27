using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    public class ChooseAllQuestion : Question
    {
        public List<string> Options { get; }
        public HashSet<int> CorrectIndices { get; }

        public ChooseAllQuestion(string header, string body, int marks,
                                 List<string> options, HashSet<int> correct)
            : base(header, body, marks)
        {
            Options = options;
            CorrectIndices = correct;
        }

        public override void Display()
        {
            Console.WriteLine(Body);
            for (int i = 0; i < Options.Count; i++)
                Console.WriteLine($"{i + 1}. {Options[i]}");
        }

        public override bool CheckAnswer(AnswerList answers)
        {
            return CorrectIndices.SetEquals(answers.SelectedIndices);
        }
        public override void ShowCorrectAnswer()
        {
            Console.WriteLine("Correct Answers:");
            foreach (int i in CorrectIndices)
                Console.WriteLine($"- {Options[i]}");
        }

    }

}
