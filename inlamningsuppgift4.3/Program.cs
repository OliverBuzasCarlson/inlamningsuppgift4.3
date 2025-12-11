using System;
namespace Inlamningsuppgift4._3
{
    class Program
    {
        static void Main(string[] args)
        {
            int summa = 0;
            for (int i = 1; i <= 5; i++)
            {
                Console.Write("Skriv ett tal: ");
                int tal = int.Parse(Console.ReadLine());
                summa += tal;
            }
            Console.WriteLine("Summan är: " + summa);
        }
    }
}