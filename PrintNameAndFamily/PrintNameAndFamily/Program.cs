using System;

namespace PrintNameAndFamily
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Enter Name : ");
            string Name = Console.ReadLine();
            Console.WriteLine("Please Enter Family : ");
            string Family = Console.ReadLine();

            string FullName = Name + Family;

            Console.WriteLine("FullName : " + FullName);

            Console.ReadKey();
        }
    }
}
