using System;

class TemperaturAnalys
{
    // Ett värde för varje dag i maj.
    // Fasta, påhittade heltal gör det lätt att kontrollera resultaten.
    // Heltal gör också att vi inte behöver avrunda inför typvärdet.
    private int[] temperaturer =
    {
        10, 12, 8, 14, 16, 12, 15, 18, 20, 17,
        15, 12, 14, 19, 21, 22, 18, 16, 15, 13,
        11, 8, 10, 14, 17, 20, 22, 19, 16, 15, 18
    };

// Visar temperaturen för alla dagar i maj
    public void VisaAllaTemperaturer()
    {
        for (int i = 0; i < temperaturer.Length; i++)
        {
            VisaDag(i + 1);
        }
    }

// Dag 1 ligger på index 0 i arrayen
    private void VisaDag(int dag)
    {
        Console.WriteLine(dag + " maj: " + temperaturer[dag - 1] + " grader.");
    }

// Räknar ut medeltemperaturen för maj
    public void VisaMedeltemperatur()
    {
        double summa = 0;

        for (int i = 0; i < temperaturer.Length; i++)
        {
            summa = summa + temperaturer[i];
        }

        double medel = summa / temperaturer.Length;

        Console.WriteLine("Medeltemperaturen är " + medel.ToString("F1") + " grader.");
    }

// Tar fram den högsta temperaturen
    public void VisaHogstaTemperatur()
    {
        int hogsta = temperaturer[0];

        for (int i = 1; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > hogsta)
            {
                hogsta = temperaturer[i];
            }
        }

        Console.WriteLine("Högsta temperaturen är " + hogsta + " grader.");

        // Visar alla dagar med samma högsta temperatur
        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == hogsta)
            {
                VisaDag(i + 1);
            }
        }
    }
}