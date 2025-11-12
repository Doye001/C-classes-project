using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Classes2
{
    internal class Student
    {
        public int Id {  get; set; }

        public int StudentNumber { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public DateTime DOB { get; set; }

        public string Course { get; set; }

        public string Email { get; set; }

        public bool IsEnrolled { get; set; } = false;





        public void Enrol(string FirstName, string LastName, string PhoneNumber, DateTime DOB) 
        {
            this.DOB = DOB;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.PhoneNumber = PhoneNumber;

            Random rnd = new Random();
            Id = rnd.Next();
            StudentNumber = rnd.Next();
                 
            Console.WriteLine("You have successfully enrolled into {course name} course");

        }

        public void Study()
        {
            Console.WriteLine("{studentID} student is studying");
        }

        public void SubmitAssignments()
        {
            Console.WriteLine("{studentID} just submitted their assignment");
        }

        public void TakeExams()
        {
            Console.WriteLine("{studentID} is taking an exam");
        }

        public int Age() 
        {
            TimeSpan timeSpan = DateTime.Now - DOB;

            int age = (int)timeSpan.TotalDays / 365;

            return age;
        }

        public void ReceiveQualification()
        {
            Console.WriteLine("Congratulations you have recieved a {qualification name} qualification");
        }
    }
}
