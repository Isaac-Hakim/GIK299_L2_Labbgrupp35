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

    // Klassen samlar datan och analyserna. Originalet ligger alltid i datumordning.
    public void VisaAllaTemperaturer()
    {
        for (int i = 0; i < temperaturer.Length; i++)
        {
            VisaDag(i + 1);
        }
    }

    private void VisaDag(int dag)
    {
        // Dag 1 finns på index 0.
        Console.WriteLine(dag + " maj: " + temperaturer[dag - 1] + " grader.");
    }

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

    public void VisaHogstaTemperatur()
    {
        int hogsta = temperaturer[0];

        for (int i = 1; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > hogsta)
                hogsta = temperaturer[i];
        }

        Console.WriteLine("Högsta temperaturen är " + hogsta + " grader.");

        // Visa samtliga dagar som delar högsta värdet.
        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == hogsta)
                VisaDag(i + 1);
        }
    }

    public void VisaLagstaTemperatur()
    {
        int lagsta = temperaturer[0];

        for (int i = 1; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] < lagsta)
                lagsta = temperaturer[i];
        }

        Console.WriteLine("Lägsta temperaturen är " + lagsta + " grader.");

        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == lagsta)
                VisaDag(i + 1);
        }
    }

    public void VisaMedian()
    {
        // Kopiera så att originalets datumordning inte ändras.
        int[] kopia = new int[temperaturer.Length];

        for (int i = 0; i < temperaturer.Length; i++)
        {
            kopia[i] = temperaturer[i];
        }

        Array.Sort(kopia);
        int mitten = kopia.Length / 2;
        double median;

        if (kopia.Length % 2 == 1)
        {
            median = kopia[mitten];
        }
        else
        {
            // Jämnt antal: medelvärdet av de två mittersta värdena.
            median = ((double)kopia[mitten - 1] + kopia[mitten]) / 2;
        }

        Console.WriteLine("Medianen är " + median.ToString("F1") + " grader.");
    }

    public void VisaSorteradeTemperaturer(bool stigande)
    {
        int[] kopia = new int[temperaturer.Length];
        int[] dagar = new int[temperaturer.Length];

        for (int i = 0; i < temperaturer.Length; i++)
        {
            kopia[i] = temperaturer[i];
            dagar[i] = i + 1;
        }

        // Enkel bubbelsortering: byt grannar som ligger i fel ordning.
        // Dagnumren flyttas samtidigt så att datum och temperatur hör ihop.
        for (int varv = 0; varv < kopia.Length - 1; varv++)
        {
            for (int i = 0; i < kopia.Length - 1 - varv; i++)
            {
                bool byt = false;

                if (stigande && kopia[i] > kopia[i + 1])
                    byt = true;
                else if (!stigande && kopia[i] < kopia[i + 1])
                    byt = true;

                if (byt)
                {
                    int tillfalligTemperatur = kopia[i];
                    kopia[i] = kopia[i + 1];
                    kopia[i + 1] = tillfalligTemperatur;

                    int tillfalligDag = dagar[i];
                    dagar[i] = dagar[i + 1];
                    dagar[i + 1] = tillfalligDag;
                }
            }
        }

        for (int i = 0; i < kopia.Length; i++)
        {
            Console.WriteLine(dagar[i] + " maj: " + kopia[i] + " grader.");
        }
    }

    public void VisaDagarOver(double grans)
    {
        bool hittad = false;

        for (int i = 0; i < temperaturer.Length; i++)
        {
            // Högre än gränsen, inte lika med.
            if (temperaturer[i] > grans)
            {
                VisaDag(i + 1);
                hittad = true;
            }
        }

        if (!hittad)
            Console.WriteLine("Ingen dag har en temperatur över " + grans + " grader.");
    }

    public void VisaDagOchGrannar(int dag)
    {
        if (dag < 1 || dag > temperaturer.Length)
        {
            Console.WriteLine("Välj en dag mellan 1 och " + temperaturer.Length + ".");
            return;
        }

        // Visa föregående dag eller meddela att den saknas.
        if (dag > 1)
        {
            VisaDag(dag - 1);
        }
        else
        {
            Console.WriteLine("Det finns ingen föregående dag i maj.");
        }

        // Visa den valda dagen.
        VisaDag(dag);

        // Visa efterföljande dag eller meddela att den saknas.
        if (dag < temperaturer.Length)
        {
            VisaDag(dag + 1);
        }
        else
        {
            Console.WriteLine("Det finns ingen efterföljande dag i maj.");
        }
    }

    public void VisaVanligasteTemperatur()
    {
        int flest = 0;

        // Ta reda på hur många gånger det vanligaste värdet förekommer.
        for (int i = 0; i < temperaturer.Length; i++)
        {
            int antal = 0;

            for (int j = 0; j < temperaturer.Length; j++)
            {
                if (temperaturer[j] == temperaturer[i])
                {
                    antal++;
                }
            }

            if (antal > flest)
            {
                flest = antal;
            }
        }

        // Om varje temperatur bara förekommer en gång finns inget typvärde.
        if (flest == 1)
        {
            Console.WriteLine("Alla temperaturer är olika.");
            return;
        }

        Console.WriteLine("Vanligaste temperaturen eller temperaturerna:");

        for (int i = 0; i < temperaturer.Length; i++)
        {
            bool redanVisad = false;

            // Kontrollera om samma temperatur finns tidigare i arrayen.
            for (int j = 0; j < i; j++)
            {
                if (temperaturer[j] == temperaturer[i])
                {
                    redanVisad = true;
                    break;
                }
            }

            if (redanVisad)
            {
                continue;
            }

            int antal = 0;

            for (int j = 0; j < temperaturer.Length; j++)
            {
                if (temperaturer[j] == temperaturer[i])
                {
                    antal++;
                }
            }

            if (antal == flest)
            {
                Console.WriteLine(
                    temperaturer[i] + " grader, förekommer " + antal + " gånger.");
            }
        }
    }
}