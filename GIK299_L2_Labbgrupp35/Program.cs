using System;

namespace GIK299_L2_Labbgrupp35;

class Program
{
    static void Main()
    {
        TemperaturAnalys analys = new TemperaturAnalys();
        bool fortsatt = true;
        while (fortsatt)
        {
            Console.WriteLine();
            Console.WriteLine("=== Disas temperaturanalys ===");
            Console.WriteLine("1. Visa alla temperaturer");
            Console.WriteLine("2. Visa medeltemperaturen");
            Console.WriteLine("3. Visa högsta temperaturen");
            Console.WriteLine("4. Visa lägsta temperaturen");
            Console.WriteLine("5. Visa medianen");
            Console.WriteLine("6. Sortera temperaturerna");
            Console.WriteLine("7. Visa dagar över en temperatur");
            Console.WriteLine("8. Visa en dag och dagarna runt den");
            Console.WriteLine("9. Visa vanligaste temperaturen");
            Console.WriteLine("0. Avsluta");
            Console.Write("Välj: ");

            string val = Console.ReadLine() ?? "0";
            Console.WriteLine();
        }   
    }
}
