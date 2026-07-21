using System;
using System.Xml.Linq;

namespace StudentAdmissionManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();

            s1.GetStudentData();
            s1.CheckScholarshipEligible();
            s1.DisplayStudentData();
            Console.ReadKey();
        }

        public class Student
        {
            public int GrNo;
            public string Name;
            public string Department;
            public int Semester;

            private bool IsScholarshipEligible;
            private int finalFees;
            private double scholarshipRate = 0.10;

            public void GetStudentData()
            {
                Console.Write("Enter GrNo: ");
                GrNo = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Name: ");
                Name = Console.ReadLine();

                Console.Write("Enter Department: ");
                Department = Console.ReadLine();

                Console.Write("Enter Semester: ");
                Semester = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Fees: ");
                finalFees = Convert.ToInt32(Console.ReadLine());
            }

        public void CheckScholarshipEligible()
        {
            if (finalFees <= 50000)
            {
                IsScholarshipEligible = true;


                finalFees = (int)(finalFees - (finalFees * scholarshipRate));
            }
            else
            {
                IsScholarshipEligible = false;
            }
        }

        public void DisplayStudentData()
        {
            Console.WriteLine("------------------------");
            Console.WriteLine("Student Details");
            Console.WriteLine("------------------------");
            Console.WriteLine("Gr No      : " + GrNo);
            Console.WriteLine("Name       : " + Name);
            Console.WriteLine("Department : " + Department);
            Console.WriteLine("Semester   : " + Semester);
            Console.WriteLine("Final Fees : " + finalFees);
            Console.WriteLine("Scholarship: " + (IsScholarshipEligible ? "Eligible" : "Not Eligible"));

        }
    }
}
}