using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Model
{
    public class PracticalExam:Exam
    {
       public PracticalExam()
        {
            SelectedAnswer = new List<Answer>();
        }
        private void HeaderExam()
        {
            Console.WriteLine("\n==============================================");
            Console.WriteLine("              Practical Exam");
            Console.WriteLine($"Number of Questions: {questions.Count}");
            Console.WriteLine($"Exam Duration: {Time.Hours} hours and {Time.Minutes} minutes");
            Console.WriteLine("==============================================\n");
        }

        public override void ShowExam()
        {
            int Select;
            HeaderExam();
            StartExam();
            for (int i = 0; i < questions.Count; i++)
            {
                Console.WriteLine($"Question {i + 1}:");
                questions[i].ShowQuestion();
                this.finalScore += questions[i].Mark;

                do
                {
                    Select = Helper.VaildInputInt("Enter Correct Answer (1 for True | 2 for False): ");
                } while (Select < 1 || Select > 2);

                SelectedAnswer.Add(new Answer() { AnswerId = Select, AnswerText = questions[i].Answers[Select - 1].AnswerText });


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
            if (q is TrueFalseQuestion)
                questions.Add(q);
            else
                throw new InvalidOperationException("Practical Exam only accepts True/False");
        }

      
    }
}
