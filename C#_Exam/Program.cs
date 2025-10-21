using C__Exam.Answers;
using C__Exam.Exam;
using C__Exam.Questions;
using C__Exam.Subjects;

namespace C__Exam
{
   internal class Program
    {
        static void Main(string[] args)
        {
            List<Question> finalQuestions = new List<Question>
{
    new MCQ_Question("Q1", "Which of the following is a programming language?", 5,
        new Answer[]
        {
            new Answer(1, "HTML"),
            new Answer(2, "Python"),
            new Answer(3, "CSS")
        }, 1 
    ),

    new TrueOrFalseQuestion("Q2", "The Earth is flat.", 3,1 ),

    new MCQ_Question("Q3", "What is the output of: 5 + 3 * 2 ?", 5,
        new Answer[]
        {
            new Answer(1, "16"),
            new Answer(2, "13"),
            new Answer(3, "11")
        }, 2 
    ),

    new TrueOrFalseQuestion("Q4", "C# is an object-oriented language.", 4, 0 )
};

            SubjectInit subjectInit = new SubjectInit();
            Subject mathSubject =  subjectInit.CreateSubject(
                1, "math",
                ExamTypes.Final,
                finalQuestions
                );

            
            Subject newSub = (Subject) mathSubject.Clone();
            newSub?.Exam?.ShowExam();
        }
    }
}
