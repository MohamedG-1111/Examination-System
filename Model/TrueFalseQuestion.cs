using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Model
{
    internal class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion() { }
        private static readonly List<Answer> answerList = new List<Answer>()
      {
    new Answer(){ AnswerId = 1, AnswerText = "True" },
    new Answer(){ AnswerId = 2, AnswerText = "False" },
};
        public TrueFalseQuestion(string body, int grade, int correctAnswer) 
            : base("True | False Question", body, grade, correctAnswer, answerList)
        {
        }

        public override void ShowQuestion()
        {
            Header = "True | False Question"; 
            this.Answers = answerList;
            base.ShowQuestion();
        }
    }
}
