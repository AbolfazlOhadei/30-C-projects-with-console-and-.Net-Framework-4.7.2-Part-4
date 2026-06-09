using System;
using System.IO;

namespace ReadFromFile
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Write The Location Of The File : ");
            string FileLocation = Console.ReadLine();
            string Data = File.ReadAllText(FileLocation + "Data.txt");
            Console.WriteLine("Data Read From File : ");
            Console.WriteLine(Data);

            Console.ReadKey();
        }
    }
}
