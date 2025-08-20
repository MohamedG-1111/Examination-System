using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Exam.Services;

namespace OOP_Exam.Model
{

    public class Subject
    {
        private static int Subjcount = 0;
        private  ExamServices Examservice = new ExamServices();

        public int Id { get; set; }
        public string Name { get; set; }

        public Exam exam { get; set; }
        public Subject()
        {
            Id = ++Subjcount;
        }

        public void CreateExam()
        {
            int type;
            do
            {
                Console.Write("Enter type of Exam Final [1] , Practical [2] : ");
                int.TryParse(Console.ReadLine(), out type);
            } while (type < 1 || type > 2);
            string Name = Helper.VaildInputString("Enter Name of Subject");

            this.Name = Name;
            switch (type)
            {
                case 1:
                    exam = new FinalExam();
                    Examservice.FinalExam(exam);
                    break;
                case 2:
                    exam = new PracticalExam();
                    Examservice.PracticalExam(exam);
                    break;
            }
            this.exam = exam;
        }
   
        public void RunExam()
        {
            int choice =Helper.VaildInputInt("Do you Want Start Exam 1 for yes || 2 for No");
            if (choice == 1)
            {
                this.exam.ShowExam();
            }
            else return;
            choice = Helper.VaildInputInt("Do you Want Show Result 1 for yes || 2 for No");
            if (choice == 1)
            {
                this.exam.ResultOfExam();
               
            }
            else return;


        }
    }
}

        

