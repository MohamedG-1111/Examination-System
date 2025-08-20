using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Model
{
    public  abstract class Question
    {
     
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }

        public int CorrectAnswer { get; set; }
        public List<Answer> Answers;
        public Question() {
            Answers = new List<Answer>();
        }
        public Question(string header, string body, int grade, int correctAnswer,List<Answer> answers)
        {
            Header = header;
            Body = body;
            Mark = grade;
            CorrectAnswer = correctAnswer;
            Answers = answers;
        }

        public virtual void ShowQuestion()
        {
            Console.WriteLine("--------------------------------------------------");
            if (!string.IsNullOrEmpty(Header))
                Console.WriteLine($"* {Header}");

            Console.WriteLine($"Question: {Body}");
            Console.WriteLine($"Mark: {Mark}");
            Console.WriteLine("Options:");

            for (int i = 0; i < Answers.Count; i++)
            {
                Console.WriteLine($"\t{i + 1}. {Answers[i].AnswerText}");
            }

            Console.WriteLine("--------------------------------------------------\n");
        }


    }
}
