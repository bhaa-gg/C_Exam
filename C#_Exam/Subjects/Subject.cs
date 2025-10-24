using C__Exam.Exam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam.Subjects
{
    internal class Subject : ICloneable

    {
        public  int Id { get; set; }
        public string? Name { get; set; }
        public Exam.Exam ?Exam { get; set; } = null;
        public Subject(int id , string? name)
        {
            Name = name;
            Id = id;
        }
        public Exam.Exam CreateExam(ExamTypes examType , int questionNumbers )
        {
            this.Exam = examType == ExamTypes.Practical
                ? new Practical(DateTime.Now, questionNumbers)
                : new Final(DateTime.Now, questionNumbers);

            return this.Exam;
        }

        public override string ToString()
        {
            return $"id = {Id} ,Name = {Name} \nExam = {Exam?.ToString()} ";
        }


        public void ShowExam (){
            this?.Exam?.ShowExam();
        }
        public object Clone()
        {
            return SubjectInit.CreateSubject(
                this.Id,
                this.Name,
                this.Exam is Practical ? ExamTypes.Practical : ExamTypes.Final,
                this.Exam.getQuestions()
            );
        }

    }
}
