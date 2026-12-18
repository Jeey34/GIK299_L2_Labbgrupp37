using System;

namespace GIK299_L2_Labbgrupp37;

public class Program
{
    public static void Main(string[] args)
    {
        TemperaturAnalys analys = new TemperaturAnalys();

        bool korProgram = true;

        while (korProgram)
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("       DISAS TEMPERATURANALYS");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Visa alla temperaturer");
            Console.WriteLine("2. Visa medeltemperatur");
            Console.WriteLine("3. Visa högsta temperatur");
            Console.WriteLine("4. Visa lägsta temperatur");
            Console.WriteLine("5. Visa mediantemperatur");
            Console.WriteLine("6. Sortera temperaturer");
            Console.WriteLine("7. Filtrera temperaturer");
            Console.WriteLine("8. Visa vald dag och närliggande dagar");
            Console.WriteLine("9. Visa vanligaste temperatur");
            Console.WriteLine("0. Avsluta");
            Console.WriteLine("========================================");
            Console.Write("Välj ett alternativ: ");

            string? val = Console.ReadLine();

            Console.WriteLine();

            switch (val)
            {
                case "1":
                    analys.VisaAllaTemperaturer();
                    break;

                case "2":
                    Console.WriteLine($"Medeltemperatur: {analys.BeraknaMedeltemperatur():F1} °C");
                    break;

                case "3":
                    analys.VisaHogstaTemperatur();
                    break;

                case "4":
                    analys.VisaLagstaTemperatur();
                    break;

                case "5":
                    Console.WriteLine($"Mediantemperatur: {analys.BeraknaMedian():F1} °C");
                    break;

                case "6":
                    Console.WriteLine("1. Stigande ordning");
                    Console.WriteLine("2. Fallande ordning");
                    Console.Write("Välj sortering: ");

                    string? sortering = Console.ReadLine();

                    if (sortering == "1")
                    {
                        analys.VisaSorteradeTemperaturer(true);
                    }
                    else if (sortering == "2")
                    {
                        analys.VisaSorteradeTemperaturer(false);
                    }
                    else
                    {
                        Console.WriteLine("Ogiltigt val.");
                    }
                    break;

                case "7":
                    Console.Write("Ange en temperaturgräns: ");

                    if (double.TryParse(Console.ReadLine(), out double grans))
                    {
                        analys.FiltreraOverTroskelvarde(grans);
                    }
                    else
                    {
                        Console.WriteLine("Ange en giltig temperatur.");
                    }
                    break;

                case "8":
                    int dag;

                    Console.Write("Ange en dag i maj (1-31): ");

                    // Kontrollerar att användaren anger en giltig dag
                    while (!int.TryParse(Console.ReadLine(), out dag)
                           || dag < 1 || dag > 31)
                    {
                        Console.Write("Felaktig dag. Försök igen (1-31): ");
                    }

                    analys.VisaDagOchGrannar(dag);
                    break;

                case "9":
                    analys.VisaVanligasteTemperatur();
                    break;

                case "0":
                    korProgram = false;
                    Console.WriteLine("Programmet avslutas.");
                    break;

                default:
                    Console.WriteLine("Ogiltigt val. Försök igen.");
                    break;
            }

            if (korProgram)
            {
                Console.WriteLine();
                Console.WriteLine("Tryck Enter för att återgå till menyn.");
                Console.ReadLine();
            }
        }
    }
}
