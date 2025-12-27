using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    public class PracticeExam : Exam
    {
        public PracticeExam(TimeSpan time, Subject subject, QuestionList questions)
            : base(time, subject, questions) { }

        public override void ShowExam()
        {
            foreach (var q in Questions)
                q.Display();
        }

        public override void ShowResult(Dictionary<Question, AnswerList> studentAnswers)
        {
            int score = Correct(studentAnswers);
            Console.WriteLine($"\nYour Score: {score}\n");

            Console.WriteLine("=== Correct Answers ===\n");
            foreach (var q in Questions)
            {
                Console.WriteLine(q.Body);
                q.ShowCorrectAnswer();
                Console.WriteLine();
            }
        }
    }

}
