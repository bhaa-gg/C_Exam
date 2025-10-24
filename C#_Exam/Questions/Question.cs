using C__Exam.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam.Questions
{
    internal abstract class Question : IComparable<Question>
    {
        public string? Header { get; set; }
        public string? Body { get; set; }
        public decimal Marks { get; set; }
        public Answer[]? AnswerList { get; set; }
        public int RightAnswer { get; set; }

        protected Question()
        {
            
        }
        protected Question(string header, string body, decimal marks  , int rightAnswer)
        {
            Header = header;
            Body = body;
            Marks = marks;
            RightAnswer = rightAnswer;
        }

        public  abstract  Question CreateQuestion();

        public  void ShowQuestion()
        {
            Console.WriteLine($"Q: {Body} ({Marks} Marks)");
            foreach (Answer ans in AnswerList)
                Console.WriteLine(ans);
        }

        public int CompareTo(Question? other)
        {
            if (other is null) return 1;
            return this.Marks.CompareTo(other?.Marks);
        }
    }
}
