using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    public class FinalExam : Exam
    {
        public FinalExam(TimeSpan time, Subject subject, QuestionList questions)
            : base(time, subject, questions) { }

        public override void ShowExam()
        {
            foreach (var q in Questions)
                q.Display();
        }

        public override void ShowResult(Dictionary<Question, AnswerList> studentAnswers)
        {
            int score = Correct(studentAnswers);
            Console.WriteLine($"Final Score: {score}");
        }
    }

}
