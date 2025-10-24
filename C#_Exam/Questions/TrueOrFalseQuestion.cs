using C__Exam.Answers;
using C__Exam.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam.Questions
{
    internal class TrueOrFalseQuestion : Question
    {

        public TrueOrFalseQuestion() : base() { }
        
        public TrueOrFalseQuestion(string header, string body, decimal marks  , int rightAnswer ) : base(header, body, marks , rightAnswer)
        {
            if (rightAnswer < 1 || rightAnswer > 2)
            {
                Console.WriteLine("⚠️ Invalid right answer index. Must be 1 (True) or 2 (False).");
                return;
            }
            this.AnswerList = new Answer[]
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };
        }

        public override Question CreateQuestion()
        {
            Console.WriteLine("\n=== Create True / False Question ===");

            string header = Helper.ReadInput<string>("Enter question header: ");
            string body = Helper.ReadInput<string>("Enter question body: ");
            decimal marks = Helper.ReadInput<decimal>("Enter question marks: ");

            Console.WriteLine("1. True");
            Console.WriteLine("2. False");

            int rightAnswer;
            while (true)
            {
                rightAnswer = Helper.ReadInput<int>("Enter the correct answer index (1 for True, 2 for False): ");
                if (rightAnswer == 1 || rightAnswer == 2)
                    break;
                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
            }

            Console.WriteLine("True/False question created successfully!\n");

            return new TrueOrFalseQuestion(header, body, marks, rightAnswer);
        }
    }
}
