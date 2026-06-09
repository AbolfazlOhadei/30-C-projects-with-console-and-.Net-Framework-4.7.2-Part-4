using System;

namespace PrintNameAndAge
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Please Enter Name : ");
            string name = Console.ReadLine();

            Console.WriteLine("Please Enter Age : ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Name : " + name);
            Console.WriteLine("Age : " + age);

            Console.ReadKey();
        }
    }
}
