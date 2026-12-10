
using System;
namespace Uppgift_6._3
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            Console.WriteLine("Hur många dagar vill du simulera?");
            int antal = int.Parse(Console.ReadLine());

            int summa = 0;

            for (int i = 0; i < antal; i++)
            {
                int temperatur = random.Next(-20, 41);

                Console.WriteLine("Dag " + (i + 1) + ": " + temperatur + " grader");

                summa = summa + temperatur;
            }

            double medel = (double)summa / antal;

            Console.WriteLine("Genomsnittstemperaturen är: " + medel.ToString("F1") + " grader");
        }
    }
}
