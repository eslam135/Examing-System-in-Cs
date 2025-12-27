using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    public class Answer
    {
        public int QuestionId { get; }
        public object Value { get; }

        public Answer(int questionId, object value)
        {
            QuestionId = questionId;
            Value = value;
        }
    }

}
