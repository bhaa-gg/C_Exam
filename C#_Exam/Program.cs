using C__Exam.Answers;
using C__Exam.Exam;
using C__Exam.Helpers;
using C__Exam.Questions;
using C__Exam.Subjects;

namespace C__Exam
{
   internal class Program
    {
        static void Main(string[] args)
        {

            #region Create Exam With create Questions

            //int subjectId = Helper.ReadInput<int>("Enter Subject Id Pleas : ");

            //string subjectName = Helper.ReadInput<string>("Enter Subject Name Pleas : ");

            //Subject mathSubject = SubjectInit.CreateSubject(subjectId, subjectName, ExamTypes.Final);

            //mathSubject?.ShowExam();
            #endregion

            #region Create Exam By Created Questions

            int subjectId2 = Helper.ReadInput<int>("Enter Subject Id Pleas : ");
            string subjectName2= Helper.ReadInput<string>("Enter Subject Name Pleas : ");
            List<Question> finalQuestions = new List<Question>
            {
                new MCQ_Question("Q1", "Which of the following is a programming language?", 5,
                    new Answer[]
                    {
                        new Answer(1, "HTML"),
                        new Answer(2, "Python"),
                        new Answer(3, "CSS")
                    }, 2
                ),

                new TrueOrFalseQuestion("Q2", "The Earth is flat.", 3,1 ),

                new MCQ_Question("Q3", "What is the output of: 5 + 3 * 2 ?", 5,
                    new Answer[]
                    {
                        new Answer(1, "16"),
                        new Answer(2, "13"),
                        new Answer(3, "11")
                    }, 3
                ),

                new TrueOrFalseQuestion("Q4", "C# is an object-oriented language.", 4, 1 )
            };
            Subject subject = SubjectInit.CreateSubject(subjectId2, subjectName2, ExamTypes.Final , finalQuestions);
            subject.ShowExam();
            #endregion


        }
    }
}
