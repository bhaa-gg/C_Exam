using C__Exam.Helpers;
using C__Exam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam.Exam
{
    internal class Practical : Exam
    {
        public Practical() : base() { }

        public Practical(DateTime examTime, int questionNumbers) : base(examTime, questionNumbers) { }
        public override void ShowExam()
        {
            Console.WriteLine("===== Practical Exam =====");
            decimal toalMarks = 0m;
            foreach (Question q in Questions)
            {
                q.ShowQuestion();
                int userAnswer = Helper.ReadInput<int>("Your Answer (ID): ");

                if (q?.AnswerList?[q.RightAnswer-1]?.AnswerId == userAnswer) toalMarks += q?.Marks ?? 0;
                Console.WriteLine($"Correct Answer: {q?.AnswerList?[q.RightAnswer-1]?.AnswerText}");
                Console.WriteLine("-----------------------------");
            }
                Console.WriteLine($"Total Marks is {toalMarks}");
        }
    }
}
