using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Day1
{
    public static class ExamLoader
    {
        public static (Subject, QuestionList) Load(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int i = 0;

            string subjectName = lines[i++].Split(':')[1].Trim();
            int minutes = int.Parse(lines[i++].Split(':')[1].Trim());
            i++; 

            Subject subject = new Subject(subjectName, 100);
            QuestionList questions = new QuestionList($"{subjectName}_log.txt");

            while (i < lines.Length)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    i++;
                    continue;
                }

                string type = lines[i++].Split(':')[1].Trim();
                string header = lines[i++].Split(':')[1].Trim();
                int marks = int.Parse(lines[i++].Split(':')[1].Trim());
                string body = lines[i++].Split(':')[1].Trim();

                if (type == "TF")
                {
                    bool answer = bool.Parse(lines[i++].Split(':')[1].Trim());
                    questions.Add(new TrueFalseQuestion(header, body, marks, answer));
                }
                else if (type == "ONE")
                {
                    var options = lines[i++].Split(':')[1]
                        .Split(',')
                        .Select(o => o.Trim())
                        .ToList();

                    int correct = int.Parse(lines[i++].Split(':')[1].Trim());
                    questions.Add(new ChooseOneQuestion(header, body, marks, options, correct));
                }
                else if (type == "ALL")
                {
                    var options = lines[i++].Split(':')[1]
                        .Split(',')
                        .Select(o => o.Trim())
                        .ToList();

                    var correct = lines[i++].Split(':')[1]
                        .Split(',')
                        .Select(int.Parse)
                        .ToHashSet();

                    questions.Add(new ChooseAllQuestion(header, body, marks, options, correct));
                }
            }

            return (subject, questions);
        }
    }
}
