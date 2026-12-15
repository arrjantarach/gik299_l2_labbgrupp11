namespace GIK299_L2_LabbGrupp11;

class Program
{
    static void Main(string[] args)
    {
        //Bestämd data för temperaturer i Maj.
        double[] mayTemperatureData =
        {
            12.4, 9.7, 14.2, 11.6, 8.3, 10.1, 13.8,
            15.6, 17.4, 10.4, 14.7, 17.4, 16.5, 13.1,
            11.8, 15.3, 18.6, 20.1, 17.4, 14.2, 12.6,
            16.8, 19.3, 21.5, 18.2, 15.7, 22.3, 17.9,
            20.6, 22.3, 8.3

        };
        TemperatureAnalyzer temperature = new TemperatureAnalyzer(mayTemperatureData, "Maj");

        //Variabler
        bool running = true;
        string input = "";

        //Meny
        while (running)
        {
            Console.WriteLine("Välkommen till Disas väderapplikation");
            Console.WriteLine();

            //Listar ut menyval.
            ListMenuItems();

            //Tar emot input och validerar.
            input = Console.ReadLine();
            string inputArg1 = "";

            if (input == "7")
            {
                while (!Int32.TryParse(inputArg1, out int inputArg1Int))
                {
                    Console.WriteLine("Skriv en temperatur så listas alla dagar som hade över den.");
                    inputArg1 = Console.ReadLine();
                }

            }
            else if (input == "8")
            {
                while (!Int32.TryParse(inputArg1, out int inputArg1Int) || inputArg1Int <= 0 || inputArg1Int > temperature.TemperatureData.Length)
                {
                    Console.WriteLine("Skriv in en dag du vill veta temperaturen på.");
                    inputArg1 = Console.ReadLine();
                }
            }

            //Väljer funktionalitet baserat på menyval.
            if (Int32.TryParse(input, out int inputInt))
            {
                switch (inputInt)
                {
                    case 1:
                        temperature.ListAllTemperatures();
                        break;

                    case 2:
                        temperature.GetAverageTemperature();
                        Console.WriteLine($"Medeltemperaturen i {temperature.DataName}: {temperature.GetAverageTemperature().ToString("F1")}°.");
                        break;

                    case 3:
                        temperature.ListHighestTemperature();
                        break;

                    case 4:
                        temperature.ListLowestTemperature();
                        break;

                    case 5:

                        Console.WriteLine($"Mediantemperaturen för {temperature.DataName} är: {temperature.GetMedianTemperature()}°.");
                        break;

                    case 6:
                        temperature.ListSortedTemperatures();
                        break;

                    case 7:
                        temperature.ListTemperaturesOverX(Convert.ToInt32(inputArg1));
                        break;

                    case 8:
                        temperature.ListTemperatureDate(Convert.ToInt32(inputArg1));
                        break;

                    case 9:
                        //Returnerar tuplevärdet till result. 
                        var result = temperature.GetMostFrequentTemperature();
                        if (result.Frequency > 1)
                        {
                            string temperatureText = "";

                            //Kommatecken eller mellanrum i utskriften beroende på indexplats.
                            for (int i = 0; i < result.Temperatures.Count; i++)
                            {
                                if (i == result.Temperatures.Count - 1)
                                {
                                    temperatureText += $"{result.Temperatures[i]:F0}°";
                                }
                                else
                                {
                                    temperatureText += $"{result.Temperatures[i]:F0}°, ";
                                }
                            }
                            Console.WriteLine($"Den mest förekommande temperaturen i {temperature.DataName} var {temperatureText} som förekommer: {result.Frequency} gånger.");
                        }
                        else if (result.Frequency <= 1)
                        {
                            Console.WriteLine("Ingen temperatur förekom mer än en gång.");
                        }
                        break;

                    case 10:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Var snäll skriv in ett giltigt värde.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Var snäll skriv in ett giltigt värde.");
            }
            Console.WriteLine();
            Console.WriteLine("------------------------------------------------");      
            Console.WriteLine();
        }
    }

    //Metod för programmets meny.
    public static void ListMenuItems()
    {
        for (int i = 1; i < 11; i++)
        {
            switch (i)
            { 
                
                case 1:
                    Console.WriteLine("1. Lista ut alla temperaturer.");
                    break;
                case 2:
                    Console.WriteLine("2. Få medeltemperaturen.");
                    break;
                case 3:
                    Console.WriteLine("3. Högsta temperaturen.");
                    break;
                case 4:
                    Console.WriteLine("4. Lägsta temperaturen.");
                    break;
                case 5:
                    Console.WriteLine("5. Mediantemperaturen.");
                    break;
                case 6:
                    Console.WriteLine("6. Sortera temperaturen i stigande ordning.");
                    break;
                case 7:
                    Console.WriteLine("7. Leta efter dagar med högre temperatur än det givna värde.");
                    break;
                case 8:
                    Console.WriteLine("8. Temperatur för en viss dag.");
                    break;
                case 9:
                    Console.WriteLine("9. Den vanligast förekommande temperaturen.");
                    break;
                case 10:
                    Console.WriteLine("10. Avsluta program.");
                    break;
                default:
                    Console.WriteLine("Skriv in ett giltigt värde.");
                    break;
            }
        }
    }
}
