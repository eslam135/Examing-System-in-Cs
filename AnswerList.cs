using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    public class AnswerList
    {
        public HashSet<int> SelectedIndices { get; } = new();
        public HashSet<bool> SelectedBools { get; } = new();
    }

}
