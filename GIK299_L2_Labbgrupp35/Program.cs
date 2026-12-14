using System;

namespace GIK299_L2_Labbgrupp35;

class Program
{
    static void Main()
    {
        // Skapar ett objekt av klassen TemperaturAnalys
        TemperaturAnalys analys = new TemperaturAnalys();

        // Styr hur länge programmet ska köras
        bool fortsatt = true;

        while (fortsatt)
        {
            // Skriver ut menyn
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

            // Anropar olika metoder beroende på användarens val
            switch (val)
            {
                case "1":
                    analys.VisaAllaTemperaturer();
                    break;

                case "2":
                    analys.VisaMedeltemperatur();
                    break;

                case "3":
                    analys.VisaHogstaTemperatur();
                    break;

                case "4":
                    analys.VisaLagstaTemperatur();
                    break;

                case "5":
                    analys.VisaMedian();
                    break;

                case "6":
                    Console.Write("Välj 1 för stigande eller 2 för fallande: ");
                    string ordning = Console.ReadLine() ?? "0";

                    // Frågar igen om användaren skriver fel
                    while (ordning != "1" && ordning != "2" && ordning != "0")
                    {
                        Console.Write("Fel val. Skriv 1 eller 2 (0 avbryter): ");
                        ordning = Console.ReadLine() ?? "0";
                    }

                    if (ordning == "1")
                    {
                        analys.VisaSorteradeTemperaturer(true);
                    }
                    else if (ordning == "2")
                    {
                        analys.VisaSorteradeTemperaturer(false);
                    }

                    break;

                case "7":
                    double grans;

                    Console.Write("Visa dagar varmare än: ");

                    // Kontrollerar att användaren skriver ett giltigt tal
                    while (!double.TryParse(Console.ReadLine(), out grans)
                           || !double.IsFinite(grans))
                    {
                        Console.Write("Fel inmatning. Skriv ett giltigt tal: ");
                    }

                    analys.VisaDagarOver(grans);
                    break;

                case "8":
                    int dag;

                    Console.Write("Ange en dag i maj (1-31): ");

                    // Kontrollerar att dagen är ett heltal mellan 1 och 31
                    while (!int.TryParse(Console.ReadLine(), out dag)
                           || dag < 1 || dag > 31)
                    {
                        Console.Write("Fel inmatning. Ange en dag mellan 1 och 31: ");
                    }

                    analys.VisaDagOchGrannar(dag);
                    break;

                case "9":
                    analys.VisaVanligasteTemperatur();
                    break;

                case "0":
                    fortsatt = false;
                    break;

                default:
                    Console.WriteLine("Fel menyval. Välj ett nummer mellan 0 och 9.");
                    break;
            }
        }

        Console.WriteLine("Programmet avslutas. Hej då!");
    }
}