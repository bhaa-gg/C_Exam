using C__Exam.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam.Questions
{
    internal class TrueOrFalseQuestion : Question
    {
        public TrueOrFalseQuestion(string header, string body, decimal marks  , int rightAnswer ) : base(header, body, marks , rightAnswer)
        {
            if (rightAnswer > 1)
            {
                Console.WriteLine("Enter right Answer Index Correct");
                return;
            }
            this.AnswerList = new Answer[]
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };
        }

    }
}
