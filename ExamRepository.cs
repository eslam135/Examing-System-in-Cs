using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Day1
{
    public static class ExamRepository
    {
        public static List<SubjectExamInfo> Discover(string folderPath)
        {
            var result = new List<SubjectExamInfo>();

            foreach (string file in Directory.GetFiles(folderPath, "*.txt"))
            {
                using var reader = new StreamReader(file);
                string? firstLine = reader.ReadLine();

                if (firstLine != null && firstLine.StartsWith("Subject:"))
                {
                    string subjectName = firstLine.Split(':')[1].Trim();
                    result.Add(new SubjectExamInfo(subjectName, file));
                }
            }

            return result;
        }
    }
}
