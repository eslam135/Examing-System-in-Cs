using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    public class Subject
    {
        public string Name { get; }
        public int MaxMarks { get; }

        public Subject(string name, int maxMarks)
        {
            Name = name;
            MaxMarks = maxMarks;
        }
    }

}
