using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Exam.Model;

namespace OOP_Exam.Services
{
    internal class QuestionServices
    {
       public void TF_Question(Exam exam)
        {
            TrueFalseQuestion TfQuestion = new TrueFalseQuestion();
            string tf_body = Helper.VaildInputString("Enter Question Body");
            TfQuestion.Body = tf_body;
            int Mark = Helper.VaildInputInt("Enter Question Mark");
            TfQuestion.Mark = Mark;
            int tf_correctAswer;
            do
            {
                tf_correctAswer = Helper.VaildInputInt("Enter Correct Answer by Id(1 for True | 2 for False) : ");

            } while (tf_correctAswer != 1 && tf_correctAswer != 2);
            TfQuestion.CorrectAnswer = tf_correctAswer;
            exam.AddQuestion(TfQuestion);
            Console.Clear();
        }
        public void QuestionfinalExam(Exam exam)
        {
            Question q;
            for (int i = 0; i < exam.NumOfQuestion; i++)
            {

                int num = Helper.VaildInputInt($"Enter type of Question {i + 1}  (1 for MCQ , 2 for True or False)");
                if (num == 1)
                {
                    q = new MCQ();
                    string body = Helper.VaildInputString("Enter Question Body");
                    q.Body = body;
                    int Mark = Helper.VaildInputInt("Enter Question Mark");
                    q.Mark = Mark;
                    int numAnswer = Helper.VaildInputInt("Enter number of Answers");

                    for (int j = 1; j <= numAnswer; j++)
                    {
                        string Answer = Helper.VaildInputString($"Enter Answer num {j}");

                        q.Answers.Add(new Answer() { AnswerId = j, AnswerText = Answer });
                    }
                    int correctAswer;
                    do
                    {
                        correctAswer = Helper.VaildInputInt("Enter Correct Answer by Id");

                    } while (correctAswer > numAnswer);
                    q.CorrectAnswer = correctAswer;
                    exam.AddQuestion(q);
                    Console.Clear();
                }
                if (num == 2)
                {
                    TF_Question(exam);
                }
            }
        }
    }
}
