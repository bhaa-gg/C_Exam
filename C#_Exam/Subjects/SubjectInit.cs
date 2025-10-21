using C__Exam.Exam;
using C__Exam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam.Subjects
{
    internal  class SubjectInit
    {


        private Exam.Exam theExam = null;
        public  Subject CreateSubject(int subjectId , string subjectName  , ExamTypes examType ,  List<Question> questions,int questionNumbers = 3 )
        {
            Subject subject = new Subject(subjectId, subjectName);
            this.theExam = subject.CreateExam(examType, questionNumbers);
            questions.Sort();
            theExam.AddQuestions(questions);
            return subject;
        }
        public void showExam()
        {
            this?.theExam?.ShowExam();
        }


    }
}
