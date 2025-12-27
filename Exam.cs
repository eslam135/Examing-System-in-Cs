using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    public abstract class Exam
    {
        public TimeSpan Time { get; }
        public Subject Subject { get; }
        public QuestionList Questions { get; }
        protected Dictionary<Question, AnswerList> ModelAnswers { get; }

        protected Exam(TimeSpan time, Subject subject, QuestionList questions)
        {
            Time = time;
            Subject = subject;
            Questions = questions;
            ModelAnswers = new Dictionary<Question, AnswerList>();
        }

        public abstract void ShowExam();
        public abstract void ShowResult(Dictionary<Question, AnswerList> studentAnswers);

        protected int Correct(Dictionary<Question, AnswerList> studentAnswers)
        {
            int score = 0;
            foreach (var q in Questions)
            {
                if (q.CheckAnswer(studentAnswers[q]))
                    score += q.Marks;
            }
            return score;
        }
    }

}
