using C__Exam.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam.Questions
{
    internal class MCQ_Question : Question
    {
        public MCQ_Question(string header, string body, decimal marks, Answer[] answers , int rightAnswer)
             : base(header, body, marks , rightAnswer)
        {
            if (rightAnswer > answers.Length)
            {
                Console.WriteLine("Enter right Answer Index Correct");
                return;
            }
            AnswerList = answers;
        }

        
    }
}
