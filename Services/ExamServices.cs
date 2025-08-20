using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Exam.Model;

namespace OOP_Exam.Services
{
    internal class ExamServices
    {
       private QuestionServices qService = new QuestionServices();
        public void ExamInfo(Exam exam)
        {
            int time;

            do
            {
                Console.WriteLine("Enter Duration Time for Exam (from 30 to 180 min)");
                int.TryParse(Console.ReadLine(), out time);
            } while (time < 30 || time > 180);
            exam.Time = TimeSpan.FromMinutes(time);
            int QNum = Helper.VaildInputInt("Enter Num of Questions");
            exam.NumOfQuestion = QNum;
            Console.WriteLine();
            Console.Clear();
        }
        public void FinalExam(Exam exam)
        {
            ExamInfo(exam);
            qService.QuestionfinalExam(exam);

        }
        public void PracticalExam(Exam exam)
        {
            ExamInfo(exam);
            for(int i = 0;i<exam.NumOfQuestion;i++)
            {
                Console.WriteLine($"\n\t ------ Question {i+1} ------------- ");
                qService.TF_Question(exam);
            }
        }
    }
}
