using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C__Exam.Questions;

namespace C__Exam.Exam
{
    internal abstract class Exam
    {

        public DateTime ExamTime { get; set; }
        public int QuestionNumbers { get; set; }
        protected Exam(){}
        protected List<Question> Questions { get; set; } = new List<Question>();
        public abstract void ShowExam();

        protected Exam(DateTime examTime , int questionNumbers )
        {
            this.ExamTime = examTime;
            this.QuestionNumbers = questionNumbers;
        }
        public void AddQuestions(List<Question> questions)=> Questions.AddRange(questions);
        
        public void AddQuestion(Question question) => Questions.Add(question);

        public List<Question> getQuestions ()=> Questions;

        public override string ToString()=> $"Exam Time: {ExamTime}, Number of Questions: {QuestionNumbers}";
    }
}
