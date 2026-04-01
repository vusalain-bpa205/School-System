using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public const string SchoolName = "Code Academy";
        private static int StudentCount = 0;
        private static int LastId = 0;
        private readonly string StudentCode;
        public Student()
        {
            StudentCode=Guid.NewGuid().ToString();
            StudentCount++;
        }
        public static int GetStudentCount() { return StudentCount; }
        public Student(string name, string surname, int age) 
        {
            Name = name;
            Surname = surname;
            Age = age;
            Id = ++LastId;
        }
        public void GetInfo()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Surname: {Surname}, Age: {Age}, StudentCode: {StudentCode}");
        }
    }

}


