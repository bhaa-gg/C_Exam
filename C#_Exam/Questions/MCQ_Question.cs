using C__Exam.Answers;
using C__Exam.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam.Questions
{
    internal class MCQ_Question : Question
    {

        public MCQ_Question() : base() { }

        public MCQ_Question(string header, string body, decimal marks, Answer[] answers , int rightAnswer)
             : base(header, body, marks , rightAnswer)
        {
            if (rightAnswer > answers.Length || rightAnswer < 1)
            {
                Console.WriteLine("⚠️ Invalid right answer index. Please enter a valid index.");
                return;
            }

            AnswerList = answers;
        }

        public  override Question CreateQuestion()
        {
            Console.WriteLine("\n=== Create MCQ Question ===");

            string header = Helper.ReadInput<string>("Enter question header: ");
            string body = Helper.ReadInput<string>("Enter question body: ");
            decimal marks = Helper.ReadInput<decimal>("Enter question marks: ");

            int numberOfAnswers = Helper.ReadInput<int>("Enter number of possible answers: ");
            Answer[] answers = new Answer[numberOfAnswers];

            for (int i = 0; i < numberOfAnswers; i++)
            {
                string answerText = Helper.ReadInput<string>($"Enter text for answer {i + 1}: ");
                answers[i] = new Answer(i + 1, answerText);
            }

            int rightAnswerIndex;
            while (true)
            {
                rightAnswerIndex = Helper.ReadInput<int>($"Enter the index of the correct answer (1 - {numberOfAnswers}): ");
                if (rightAnswerIndex >= 1 && rightAnswerIndex <= numberOfAnswers)
                    break;
                Console.WriteLine("Invalid index. Please try again.");
            }

            Console.WriteLine("✅ MCQ question created successfully!\n");

            return new MCQ_Question(header, body, marks, answers, rightAnswerIndex);
        }
    }
}
