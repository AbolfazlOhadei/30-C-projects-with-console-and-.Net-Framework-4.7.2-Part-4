using System;

namespace PersianToGregorianYearConverter
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Enter The Solar Year : ");
            int persianYear = Convert.ToInt32(Console.ReadLine());

            int gregorianYear = persianYear + 621;

            Console.WriteLine("Equivalent To The AD Year : " + gregorianYear);

            Console.ReadKey();
        }
    }
}
