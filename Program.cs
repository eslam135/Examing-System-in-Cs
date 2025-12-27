using System;
using System.Collections.Generic;

namespace Day1
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Examination System ===\n");

            var subjects = ExamRepository.Discover("Exams");

            if (subjects.Count == 0)
            {
                Console.WriteLine("No exams found.");
                return;
            }
            bool keepGoing = true;
            while (keepGoing)
            {
                Console.WriteLine("Available Subjects:");
                for (int i = 0; i < subjects.Count; i++)
                    Console.WriteLine($"{i + 1}. {subjects[i].SubjectName}");

                Console.Write("\nChoose Subject: ");
                int subjectChoice = int.Parse(Console.ReadLine()) - 1;

                var selectedExam = subjects[subjectChoice];

                Console.WriteLine("\nChoose Exam Type:");
                Console.WriteLine("1. Practice Exam");
                Console.WriteLine("2. Final Exam");
                Console.Write("Choice: ");
                int examType = int.Parse(Console.ReadLine());

                var (subject, questions) = ExamLoader.Load(selectedExam.FilePath);

                Exam exam = examType == 1
                    ? new PracticeExam(TimeSpan.FromMinutes(30), subject, questions)
                    : new FinalExam(TimeSpan.FromMinutes(30), subject, questions);

                var studentAnswers = new Dictionary<Question, AnswerList>();

                Console.WriteLine($"\nSubject: {subject.Name}\n");

                foreach (Question q in questions)
                {
                    q.Display();
                    AnswerList answers = new AnswerList();

                    if (q is TrueFalseQuestion)
                    {
                        Console.Write("Answer (true/false): ");
                        answers.SelectedBools.Add(bool.Parse(Console.ReadLine()));
                    }
                    else if (q is ChooseOneQuestion)
                    {
                        Console.Write("Answer (number): ");
                        answers.SelectedIndices.Add(int.Parse(Console.ReadLine()) - 1);
                    }
                    else if (q is ChooseAllQuestion)
                    {
                        Console.Write("Answers (comma separated): ");
                        foreach (var x in Console.ReadLine().Split(','))
                            answers.SelectedIndices.Add(int.Parse(x.Trim()) - 1);
                    }

                    studentAnswers[q] = answers;
                    Console.WriteLine();
                }

                exam.ShowResult(studentAnswers);

                Console.WriteLine("\nExam Finished.");
                Console.WriteLine("Continue Examing?");
                Console.WriteLine("y to continue, n to leave");
                char? input = Console.ReadLine()[0];
                if(input != 'y' && input != 'Y')
                {
                    keepGoing = false;
                }

            }
        }
    }
}
