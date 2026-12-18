namespace GIK299_L2_Labbgrupp37;

public class TemperaturAnalys
{
    // Array med temperaturer för alla 31 dagar i maj
    private double[] temperaturer;

    // Konstruktor som lägger in temperaturerna när objektet skapas
    public TemperaturAnalys()
    {
        temperaturer = new double[]
        {
            12.5, 13.0, 14.2, 11.8, 10.5, 12.0, 15.3, 16.8, 17.5, 14.2,
            13.5, 12.8, 11.0, 14.2, 15.0, 18.2, 19.5, 21.0, 21.0, 18.4,
            16.2, 14.8, 13.9, 12.5, 14.0, 15.5, 17.2, 19.0, 20.1, 16.5, 15.2
        };
    }

    // 1. Skriver ut alla dagar och deras temperatur
    public void VisaAllaTemperaturer()
    {
        Console.WriteLine("Temperaturer i maj:");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            Console.WriteLine($"Dag {i + 1}: {temperaturer[i]:F1} °C");
        }
    }

    // 2. Räknar ut medeltemperaturen
    public double BeraknaMedeltemperatur()
    {
        double summa = 0;

        for (int i = 0; i < temperaturer.Length; i++)
        {
            summa = summa + temperaturer[i];
        }

        double medel = summa / temperaturer.Length;
        return medel;
    }

    // 3. Letar upp den högsta temperaturen och vilka dagar den var
    public void VisaHogstaTemperatur()
    {
        double hogsta = temperaturer[0];

        // Första loopen hittar högsta värdet
        for (int i = 1; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > hogsta)
            {
                hogsta = temperaturer[i];
            }
        }

        Console.WriteLine($"Högsta temperaturen var {hogsta:F1} °C");
        Console.Write("Dag(ar): ");

        // Andra loopen skriver ut alla dagar som hade det värdet
        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == hogsta)
            {
                Console.Write($"{i + 1} ");
            }
        }
        Console.WriteLine();
    }

    // 4. Letar upp den lägsta temperaturen och vilka dagar den var
    public void VisaLagstaTemperatur()
    {
        double lagsta = temperaturer[0];

        for (int i = 1; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] < lagsta)
            {
                lagsta = temperaturer[i];
            }
        }

        Console.WriteLine($"Lägsta temperaturen var {lagsta:F1} °C");
        Console.Write("Dag(ar): ");

        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == lagsta)
            {
                Console.Write($"{i + 1} ");
            }
        }
        Console.WriteLine();
    }

    // 5. Räknar ut medianen på en kopia av arrayen
    public double BeraknaMedian()
    {
        double[] kopia = KopieraArray();
        Sortera(kopia, true);

        int mitten = kopia.Length / 2;

        if (kopia.Length % 2 != 0)
        {
            return kopia[mitten];
        }
        else
        {
            return (kopia[mitten - 1] + kopia[mitten]) / 2.0;
        }
    }

    // 6. Sorterar och visar temperaturerna stigande eller fallande
    public void VisaSorteradeTemperaturer(bool stigande)
    {
        double[] kopia = KopieraArray();
        Sortera(kopia, stigande);

        if (stigande)
        {
            Console.WriteLine("Temperaturer sorterade i stigande ordning:");
        }
        else
        {
            Console.WriteLine("Temperaturer sorterade i fallande ordning:");
        }

        for (int i = 0; i < kopia.Length; i++)
        {
            Console.WriteLine($"{kopia[i]:F1} °C");
        }
    }

    // 7. Visar dagar som var varmare än tröskelvärdet
    public void FiltreraOverTroskelvarde(double grans)
    {
        Console.WriteLine($"Dagar över {grans:F1} °C:");
        bool hittade = false;

        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > grans)
            {
                Console.WriteLine($"Dag {i + 1}: {temperaturer[i]:F1} °C");
                hittade = true;
            }
        }

        if (hittade == false)
        {
            Console.WriteLine("Det fanns inga dagar över den temperaturen.");
        }
    }

    // 8. Visar vald dag samt dagen före och efter
    public void VisaDagOchGrannar(int dag)
    {
        int index = dag - 1;

        if (dag > 1)
        {
            Console.WriteLine($"Dagen före (dag {dag - 1}): {temperaturer[index - 1]:F1} °C");
        }
        else
        {
            Console.WriteLine("Dagen före: Finns ingen (första dagen i maj).");
        }

        Console.WriteLine($"Vald dag (dag {dag}): {temperaturer[index]:F1} °C");

        if (dag < temperaturer.Length)
        {
            Console.WriteLine($"Dagen efter (dag {dag + 1}): {temperaturer[index + 1]:F1} °C");
        }
        else
        {
            Console.WriteLine("Dagen efter: Finns ingen (sista dagen i maj).");
        }
    }

    // 9. Hittar den temperatur som förekommer flest gånger
    public void VisaVanligasteTemperatur()
    {
        double vanligastTemp = temperaturer[0];
        int flestGanger = 0;

        for (int i = 0; i < temperaturer.Length; i++)
        {
            int raknare = 0;

            for (int j = 0; j < temperaturer.Length; j++)
            {
                if (temperaturer[j] == temperaturer[i])
                {
                    raknare++;
                }
            }

            if (raknare > flestGanger)
            {
                flestGanger = raknare;
                vanligastTemp = temperaturer[i];
            }
        }

        Console.WriteLine($"Vanligaste temperaturen är {vanligastTemp:F1} °C (den förekom {flestGanger} gånger).");
    }

    // Hjälpmetod för att kopiera arrayen så originalet inte förstörs
    private double[] KopieraArray()
    {
        double[] kopia = new double[temperaturer.Length];
        for (int i = 0; i < temperaturer.Length; i++)
        {
            kopia[i] = temperaturer[i];
        }
        return kopia;
    }

    // Hjälpmetod som sorterar en array med bubble sort
    private void Sortera(double[] lista, bool stigande)
    {
        for (int i = 0; i < lista.Length - 1; i++)
        {
            for (int j = 0; j < lista.Length - 1 - i; j++)
            {
                if (stigande)
                {
                    if (lista[j] > lista[j + 1])
                    {
                        double temp = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = temp;
                    }
                }
                else
                {
                    if (lista[j] < lista[j + 1])
                    {
                        double temp = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = temp;
                    }
                }
            }
        }
    }
}