
namespace ConsoleApp15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1=new Student("John", "Doe", 20);
            Student s2=new Student("Jane", "Smith", 22);
            Student s3=new Student("Alice", "Johnson", 19);
            s1.GetInfo();
            s2.GetInfo();
            s3.GetInfo();
            Console.WriteLine( $"Total students: {Student.GetStudentCount()}" );
        }
    }
}
