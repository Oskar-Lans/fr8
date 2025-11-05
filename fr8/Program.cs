using System;
namespace fråga8
{
    class Program
    {
        static void Main(string[] args)
        {
            int produkt = 1;
            for(int i = 1; i <= 5; i++)
            {
                produkt *= i;
            }
            Console.WriteLine($"Produkten av heltalen mellan 1 och 5 är {produkt}");
        }
    }
}