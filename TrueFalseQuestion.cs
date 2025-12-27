using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; }

        public TrueFalseQuestion(string header, string body, int marks, bool correct)
            : base(header, body, marks)
        {
            CorrectAnswer = correct;
        }

        public override void Display()
        {
            Console.WriteLine(Body);
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }

        public override bool CheckAnswer(AnswerList answers)
        {
            return answers.SelectedBools.Contains(CorrectAnswer);
        }
        public override void ShowCorrectAnswer()
        {
            Console.WriteLine($"Correct Answer: {CorrectAnswer}");
        }


    }

}
