using System;


namespace PrintDayOfWeek
{
    class Program
    {
        static void Main(string[] args)
        {
            string DayOfWeek = DateTime.Now.DayOfWeek.ToString();
            Console.WriteLine("Day Of The Week: " + DayOfWeek);
            Console.ReadKey();
        }
    }
}
