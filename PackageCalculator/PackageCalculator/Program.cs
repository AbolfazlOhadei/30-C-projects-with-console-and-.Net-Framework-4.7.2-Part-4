using System;

namespace PackageCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Rnter The Total Number Of Items :");
            int totalItems = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Please Rnter The Capacity Of Each Package :");
            int capacityPerPackage = Convert.ToInt32(Console.ReadLine());

            double numberOfPackages = (double)totalItems / capacityPerPackage;
            int totalPackages = (int)Math.Ceiling(numberOfPackages);

            Console.WriteLine("The Number Of Packages Required : " + totalPackages);

            Console.ReadKey();
        }
    }
}
