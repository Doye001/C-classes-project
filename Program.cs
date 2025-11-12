namespace Classes2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();


            student.Enrol("Adigun Adedoye", "Digital production design and development", "0725463878", new DateTime(2007, 4, 13));
            student.IsEnrolled = true;
           
                        
            Console.WriteLine("Student Name: " + student.FirstName);
            Console.WriteLine("Student Name: " + student.LastName);
            Console.WriteLine("Student Age: " + student.Age);
            Console.WriteLine("Course: " + student.Course);
            Console.WriteLine("Email: " + student.Email);
            Console.WriteLine("Enrollment Status: " + (student.IsEnrolled ? "Enrolled" : "Not Enrolled"));
        }
    }
    
}
