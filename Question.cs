using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    public abstract class Question
    {
        public string Header { get; }
        public string Body { get; }
        public int Marks { get; }

        protected Question(string header, string body, int marks)
        {
            Header = header;
            Body = body;
            Marks = marks;
        }

        public abstract void Display();
        public abstract bool CheckAnswer(AnswerList answers);
        public abstract void ShowCorrectAnswer();

        public override string ToString()
        {
            return $"{Header} | {Body} | Marks: {Marks}";
        }
    }

}
