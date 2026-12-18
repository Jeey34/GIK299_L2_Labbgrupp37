namespace GIK299_L2_Labbgrupp37;

class Program
{
    static void Main(string[] args)
    {
        // Instansierar ett objekt av vår egen analysklass som ansvarar för maj månads temperaturdata
        TemperaturAnalys analys = new TemperaturAnalys();

        bool korProgram = true;

        while (korProgram)
        {
            Console.Clear();
            Console.WriteLine("=== Disas Temperaturanalys – Maj ===");
            Console.WriteLine("1. Visa temperaturer för alla dagar i maj");
            Console.WriteLine("2. Visa medeltemperaturen för maj");
            Console.WriteLine("3. Hitta dag(ar) med högsta temperatur");
            Console.WriteLine("4. Hitta dag(ar) med lägsta temperatur");
            Console.WriteLine("5. Visa mediantemperaturen för maj");
            Console.WriteLine("6. Sortera temperaturer (stigande/fallande)");
            Console.WriteLine("7. Filtrera dagar över ett tröskelvärde");
            Console.WriteLine("8. Sök temperatur för specifik dag (inkl. dag före/efter)");
            Console.WriteLine("9. Visa vanligast förekommande temperatur");
            Console.WriteLine("0. Avsluta");
            Console.Write("\nVälj ett alternativ (0-9): ");

            string val = Console.ReadLine() ?? "";
            Console.WriteLine();

            switch (val)
            {
                case "1":
                    analys.VisaAllaTemperaturer();
                    break;

                case "2":
                    double medel = analys.BeraknaMedeltemperatur();
                    Console.WriteLine($"Medeltemperaturen för maj är: {medel:F1} °C");
                    break;

                case "3":
                    analys.VisaHogstaTemperatur();
                    break;

                case "4":
                    analys.VisaLagstaTemperatur();
                    break;

                case "5":
                    double median = analys.BeraknaMedian();
                    Console.WriteLine($"Mediantemperaturen för maj är: {median:F1} °C");
                    break;

                case "6":
                    Console.Write("Vill du sortera i stigande (S) eller fallande (F) ordning? ");
                    string ordning = (Console.ReadLine() ?? "").Trim().ToUpper();
                    if (ordning == "S")
                    {
                        analys.VisaSorteradeTemperaturer(stigande: true);
                    }
                    else if (ordning == "F")
                    {
                        analys.VisaSorteradeTemperaturer(stigande: false);
                    }
                    else
                    {
                        Console.WriteLine("Ogiltigt val. Ange S eller F.");
                    }
                    break;

                case "7":
                    Console.Write("Ange tröskelvärde i grader (°C): ");
                    if (double.TryParse(Console.ReadLine(), out double troskelvarde))
                    {
                        analys.FiltreraOverTroskelvarde(troskelvarde);
                    }
                    else
                    {
                        Console.WriteLine("Ogiltig inmatning. Ange ett giltigt tal.");
                    }
                    break;

                case "8":
                    // Loopar tills meteorologen matar in en giltig dag mellan 1 och 31 (enligt förtydligandet)
                    int dag;
                    while (true)
                    {
                        Console.Write("Ange en dag i maj (1-31): ");
                        if (int.TryParse(Console.ReadLine(), out dag) && dag >= 1 && dag <= 31)
                        {
                            break;
                        }
                        Console.WriteLine("Ogiltig dag! Du måste ange ett heltal mellan 1 och 31.");
                    }
                    analys.VisaDagOchGrannar(dag);
                    break;

                case "9":
                    analys.VisaVanligasteTemperatur();
                    break;

                case "0":
                    korProgram = false;
                    Console.WriteLine("Avslutar programmet...");
                    break;

                default:
                    Console.WriteLine("Ogiltigt menyval. Välj en siffra mellan 0 och 9.");
                    break;
            }

            if (korProgram)
            {
                Console.WriteLine("\nTryck på valfri tangent för att återgå till menyn...");
                Console.ReadKey();
            }
        }
    }
}