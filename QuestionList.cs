using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Day1
{
    public class QuestionList : List<Question>
    {
        private readonly string _logFilePath;

        public QuestionList(string filePath)
        {
            _logFilePath = filePath;
        }

        public new void Add(Question question)
        {
            base.Add(question);
            LogQuestion(question);
        }

        private void LogQuestion(Question question)
        {
            using TextWriter writer = new StreamWriter(_logFilePath, true);
            writer.WriteLine(question.ToString());
        }

        public IEnumerable<string?> ReadLoggedQuestions()
        {
            using TextReader reader = new StreamReader(_logFilePath);
            while (reader?.Peek() != -1)
                yield return reader?.ReadLine();
        }

    }
}
