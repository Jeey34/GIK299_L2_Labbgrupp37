namespace GIK299_L2_Labbgrupp37;

public class TemperaturAnalys
{
    private double[] temperaturer;

    public TemperaturAnalys()
    {
        temperaturer = new double[31]
        {
            12.5, 13.0, 14.2, 11.8, 10.5, 12.0, 15.3, 16.8, 17.5, 14.2,
            13.5, 12.8, 11.0, 14.2, 15.0, 18.2, 19.5, 21.0, 21.0, 18.4,
            16.2, 14.8, 13.9, 12.5, 14.0, 15.5, 17.2, 19.0, 20.1, 16.5, 15.2
        };
    }

    public void VisaAllaTemperaturer()
    {
        Console.WriteLine("--- Temperaturer i maj ---");
        for (int i = 0; i < temperaturer.Length; i++)
        {
            Console.WriteLine($"Dag {i + 1}: {temperaturer[i]:F1} °C");
        }
    }

    public double BeraknaMedeltemperatur()
    {
        double summa = 0;
        for (int i = 0; i < temperaturer.Length; i++)
        {
            summa += temperaturer[i];
        }
        return summa / temperaturer.Length;
    }

    public void VisaHogstaTemperatur()
    {
        double hogsta = temperaturer[0];

        for (int i = 1; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > hogsta)
            {
                hogsta = temperaturer[i];
            }
        }

        Console.WriteLine($"Högsta temperaturen i maj var {hogsta:F1} °C.");
        Console.Write("Detta inträffade dag: ");

        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == hogsta)
            {
                Console.Write($"{i + 1} ");
            }
        }
        Console.WriteLine();
    }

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

        Console.WriteLine($"Lägsta temperaturen i maj var {lagsta:F1} °C.");
        Console.Write("Detta inträffade dag: ");

        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] == lagsta)
            {
                Console.Write($"{i + 1} ");
            }
        }
        Console.WriteLine();
    }

    public double BeraknaMedian()
    {
        double[] kopia = KopieraArray(temperaturer);
        SorteraArray(kopia, true);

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

    public void VisaSorteradeTemperaturer(bool stigande)
    {
        double[] kopia = KopieraArray(temperaturer);
        SorteraArray(kopia, stigande);

        string riktning = stigande ? "stigande" : "fallande";
        Console.WriteLine($"--- Temperaturer sorterade i {riktning} ordning ---");

        for (int i = 0; i < kopia.Length; i++)
        {
            Console.WriteLine($"{kopia[i]:F1} °C");
        }
    }

    public void FiltreraOverTroskelvarde(double troskelvarde)
    {
        Console.WriteLine($"--- Dagar med temperatur över {troskelvarde:F1} °C ---");
        bool hittadeNagot = false;

        for (int i = 0; i < temperaturer.Length; i++)
        {
            if (temperaturer[i] > troskelvarde)
            {
                Console.WriteLine($"Dag {i + 1}: {temperaturer[i]:F1} °C");
                hittadeNagot = true;
            }
        }

        if (!hittadeNagot)
        {
            Console.WriteLine("Inga dagar hade en temperatur över detta tröskelvärde.");
        }
    }

    public void VisaDagOchGrannar(int dag)
    {
        int index = dag - 1;

        Console.WriteLine($"--- Temperaturinformation för dag {dag} ---");

        if (dag > 1)
        {
            Console.WriteLine($"Dagen före (dag {dag - 1}): {temperaturer[index - 1]:F1} °C");
        }
        else
        {
            Console.WriteLine("Dagen före: Ingen data (första dagen i maj).");
        }

        Console.WriteLine($"Vald dag (dag {dag}): {temperaturer[index]:F1} °C");

        if (dag < temperaturer.Length)
        {
            Console.WriteLine($"Dagen efter (dag {dag + 1}): {temperaturer[index + 1]:F1} °C");
        }
        else
        {
            Console.WriteLine("Dagen efter: Ingen data (sista dagen i maj).");
        }
    }

    public void VisaVanligasteTemperatur()
    {
        double[] unikaVarden = new double[temperaturer.Length];
        int[] antal = new int[temperaturer.Length];
        int unikaRaknare = 0;

        for (int i = 0; i < temperaturer.Length; i++)
        {
            bool finnsRedan = false;
            for (int j = 0; j < unikaRaknare; j++)
            {
                if (unikaVarden[j] == temperaturer[i])
                {
                    antal[j]++;
                    finnsRedan = true;
                    break;
                }
            }

            if (!finnsRedan)
            {
                unikaVarden[unikaRaknare] = temperaturer[i];
                antal[unikaRaknare] = 1;
                unikaRaknare++;
            }
        }

        int maxAntal = 0;
        for (int i = 0; i < unikaRaknare; i++)
        {
            if (antal[i] > maxAntal)
            {
                maxAntal = antal[i];
            }
        }

        Console.WriteLine($"Vanligast förekommande temperatur (förekom {maxAntal} gånger):");
        for (int i = 0; i < unikaRaknare; i++)
        {
            if (antal[i] == maxAntal)
            {
                Console.WriteLine($"{unikaVarden[i]:F1} °C");
            }
        }
    }

    private double[] KopieraArray(double[] original)
    {
        double[] kopia = new double[original.Length];
        for (int i = 0; i < original.Length; i++)
        {
            kopia[i] = original[i];
        }
        return kopia;
    }

    private void SorteraArray(double[] array, bool stigande)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            for (int j = 0; j < array.Length - 1 - i; j++)
            {
                bool bytPlats = stigande
                    ? array[j] > array[j + 1]
                    : array[j] < array[j + 1];

                if (bytPlats)
                {
                    double temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }
    }
}