using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    public class SubjectExamInfo
    {
        public string SubjectName { get; }
        public string FilePath { get; }

        public SubjectExamInfo(string subjectName, string filePath)
        {
            SubjectName = subjectName;
            FilePath = filePath;
        }
    }

}
