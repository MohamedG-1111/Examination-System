using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Model
{
    public class FinalExam:Exam
    {
        public FinalExam()
        {
            SelectedAnswer = new List<Answer>();
        }
        private void HeaderExam()
        {
            Console.WriteLine("\n==============================================");
            Console.WriteLine($"       Practical Exam");
            Console.WriteLine($"Number of Questions: {questions.Count}");
            Console.WriteLine($"Exam Duration: {Time.Hours} hours and {Time.Minutes} minutes");
            Console.WriteLine("==============================================\n");
        }
        public override void ShowExam()
        {
            int Select;
            StartExam();
            HeaderExam();
            for (int i = 0; i < questions.Count; i++)
            {

                Console.WriteLine($"Question {i + 1}:");
                questions[i].ShowQuestion();
                this.finalScore += questions[i].Mark;
                Console.WriteLine();
                do
                {
                    Select = Helper.VaildInputInt("Enter Correct Answer by Id: ");
                }
                while (Select < 1 || Select > questions[i].Answers.Count);
                   SelectedAnswer.Add(new Answer() { AnswerId=Select,AnswerText= questions[i].Answers[Select-1].AnswerText});
                Console.WriteLine("----------------------------------------------\n");
                if (i < questions.Count - 1)
                {
                    Console.Clear();
                    HeaderExam();
                }
            }
          
            Console.WriteLine("All questions completed. Thank you!\n");
            Console.Clear();
        }
        public override void AddQuestion(Question q)
        {
            if (q is TrueFalseQuestion || q is MCQ)
                questions.Add(q);
            else
                throw new InvalidOperationException("Final Exam only accepts True/False or MCQ questions.");
        }

       

    }
}
