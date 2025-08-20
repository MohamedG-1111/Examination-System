using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Model
{
    public  abstract class Exam
    {
        public TimeSpan Time { get; set; }
        public int NumOfQuestion { get; set; }

        public List<Question> questions=new List<Question>();
        public List<Answer> SelectedAnswer;
        public int finalScore {  get; set; }

        private DateTime StartTime;
        private DateTime EndTime;

        public void StartExam()
        {
            StartTime = DateTime.Now;
        }

        public void FinishExam()
        {
            EndTime = DateTime.Now;
        }

        public abstract void ShowExam();
        public abstract void AddQuestion(Question q);
        public virtual void ResultOfExam()
        {
            FinishExam();
            int TotalGrade = 0;
            if (questions.Count == 0 || SelectedAnswer.Count == 0)
            {
                Console.WriteLine("You must take the exam first!");
                return;
            }

            for (int i = 0; i < questions.Count; i++)
            {
                Console.WriteLine($"Question {i + 1} : {questions[i].Body}");
                Console.WriteLine($"Correct Answer   : {questions[i].Answers[questions[i].CorrectAnswer - 1].AnswerText}");
                Console.WriteLine($"Your   Answer    : {SelectedAnswer[i].AnswerText}");

                if (SelectedAnswer[i].AnswerId == questions[i].CorrectAnswer)
                {
                    TotalGrade += questions[i].Mark;
                    Console.WriteLine("\n\t Correct Answer ");
                }
                else
                {

                    Console.WriteLine("\n\t Incorrect Answer ");
                }

                Console.WriteLine("\n-------------------------------------------\n");
            }
            TimeSpan duration = EndTime - StartTime;
            Console.WriteLine($"You take {TotalGrade} from {finalScore}");
            Console.WriteLine($"Time spent: {duration.Minutes} minutes and {duration.Seconds} seconds from {Time.Hours} Hours,{Time.Minutes} minutes");
            Console.WriteLine("Thanks !");

        }

    }
}
