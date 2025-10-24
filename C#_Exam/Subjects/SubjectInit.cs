using C__Exam.Exam;
using C__Exam.Helpers;
using C__Exam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam.Subjects
{
    internal  static class SubjectInit
    {
        public static Subject CreateSubject(int subjectId, string subjectName, ExamTypes examType, List<Question>? questions = null)
        {
            Subject subject = new Subject(subjectId, subjectName);
            questions = questions is  null ?  CreateQuestoins(examType) : questions;
            subject.Exam = subject.CreateExam(examType, questions.Count);
            questions.Sort();
            subject.Exam.AddQuestions(questions);
            return subject;
        }

        private static List<Question> CreateQuestoins(ExamTypes examType)
        {
            List<Question>  questions = new List<Question>();
            Question  ?theQuestion  = null;
            int questionsNum = Helper.ReadInput<int>("Enter Questions Numbers Please : ");

            for (int i = 0; i < questionsNum; i++)
            {

                if (examType.Equals(ExamTypes.Final)) {
                    int questionType = Helper.ReadInput<int>("""
                    Enter 1 For MCQ Question
                    Enter 2 For True and False Question
                    Question Type : 
                    """);
                    if (questionType == 1) theQuestion = new MCQ_Question().CreateQuestion();
                    else theQuestion = new TrueOrFalseQuestion().CreateQuestion();
                }
                else theQuestion = new MCQ_Question().CreateQuestion();

                questions.Add(theQuestion);
            }
            return questions;
        }

    }
}
