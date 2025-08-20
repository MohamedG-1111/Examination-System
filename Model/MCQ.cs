using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Model
{
    internal class MCQ : Question
    {
        public MCQ(string body, int grade, int correctAnswer, List<Answer> answers) : base("MCQ Question", body, grade, correctAnswer, answers)
        {
        }
        public MCQ() { }    
        public override void ShowQuestion()
        {
            Header = "MCQ Question";
            base.ShowQuestion();
        }
    }
}
