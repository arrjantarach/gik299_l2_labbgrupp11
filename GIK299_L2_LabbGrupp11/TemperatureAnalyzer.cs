using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_L2_LabbGrupp11
{
    public class TemperatureAnalyzer
    {
        //Properties
        public double[] TemperatureData { get; set; }
        public string DataName { get; private set; }

        //Konstuktor
        public TemperatureAnalyzer(double[] temperatureData, string dataName)
        {
            TemperatureData = temperatureData;
            DataName = dataName;
        }

        //Metod för att lista alla temperaturer.
        public void ListAllTemperatures()
        {
            int i = 0;
            Console.WriteLine($"Här är alla temperaturer i {DataName}.");
            foreach (double temperatureValue in TemperatureData)
            {
                Console.WriteLine($"Dag {i + 1}: {temperatureValue:F0}°.");
                i++;
            }
        }

        //Metod för att få fram medeltemperaturen.
        public double GetAverageTemperature()
        {
            double allTemperatures = 0;

            foreach (double temperatureValue in TemperatureData)
            {
                allTemperatures += temperatureValue;
            }

            return allTemperatures / TemperatureData.Length;
        }

        //Metod för att få fram den högsta temperaturen.
        public void ListHighestTemperature()
        {
            double highestTemperature = 0;

            List<int> daysWithHighestTemperature = new List<int>();

            //Ta reda på högsta temperatur.
            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] >= highestTemperature)
                {
                    highestTemperature = TemperatureData[i];
                }
            }

            //Lägger till dagar med den högsta temperaturen i listan.
            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] >= highestTemperature)
                {
                    daysWithHighestTemperature.Add(i);
                }
            }

            //Ändrar utskriften med komma eller mellanrum beroende på om det är det sista värdet i listan eller inte.
            string daysText = "";
            for (int i = 0; i < daysWithHighestTemperature.Count; i++)
            {
                if (i == daysWithHighestTemperature.Count - 1)
                {
                    daysText += $"{daysWithHighestTemperature[i] + 1}";
                }
                else
                {
                    daysText += $"{daysWithHighestTemperature[i] + 1}, ";
                }
            }

            Console.WriteLine($"Den högsta temperaturen i {DataName} var dag: {daysText} med temperaturen {highestTemperature:F0}°.");
        }

        //Metod för lägsta temperatur.
        public void ListLowestTemperature()
        {
            double lowestTemperature = 100;

            List<int> daysWithLowestTemperature = new List<int>();

            //Tar reda på den lägsta temperaturen.
            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] <= lowestTemperature)
                {
                    lowestTemperature = TemperatureData[i];
                }
            }

            //Lägger till dagar med den lägsta temperaturen i listan.
            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] <= lowestTemperature)
                {
                    daysWithLowestTemperature.Add(i);
                }
            }

            //Ändrar utskriften med komma eller mellanrum beroende på om det är det sista värdet i listan eller inte.
            string daysText = "";
            for (int i = 0; i < daysWithLowestTemperature.Count; i++)
            {
                if (i == daysWithLowestTemperature.Count - 1)
                {
                    daysText += $"{daysWithLowestTemperature[i] + 1}";
                }
                else
                {
                    daysText += $"{daysWithLowestTemperature[i] + 1}, ";
                }
            }

            Console.WriteLine($"Den lägsta temperaturen i {DataName} var dag: {daysText} med temperaturen: {lowestTemperature:F0}°.");
        }

        //Metod för att få fram medianen.
        public double GetMedianTemperature()
        {
            //Klonar och sorterar en ny array. Använder Clone för att inte påverka den existerande arrayen.
            double[] sortedTemperatures = (double[])TemperatureData.Clone();
            Array.Sort(sortedTemperatures);

            //Udda nummer
            if (sortedTemperatures.Length % 2 == 1)
            {
                int medianIndex = Convert.ToInt32(sortedTemperatures.Length / 2);
                double medianTemperature = sortedTemperatures[medianIndex];
                return medianTemperature;
            }

            //Jämna nummer
            else
            {
                //När vi jobbar med ett jämnt antal nummer så tar vi medelvärdet av den övre och undre medianen.
                int upperMedianIndex = sortedTemperatures.Length / 2;
                int lowerMedianIndex = upperMedianIndex - 1;

                double upperTemperature = sortedTemperatures[upperMedianIndex];
                double lowerTemperature = sortedTemperatures[lowerMedianIndex];

                double medianTemperature = (upperTemperature + lowerTemperature) / 2;

                return medianTemperature;
            }
        }

        //Metod för att sortera temperaturerna.
        public void ListSortedTemperatures()
        {
            //Klonar och sorterar till en ny array. Använder Clone för att inte påverka den existerande arrayen.
            /*double[] sortedTemperatures = (double[])TemperatureData.Clone();
            Array.Sort(sortedTemperatures);
            Console.WriteLine($"Här kommer temperaturen i {DataName} sorterad, från lägst till högst.");

            foreach (double temperature in sortedTemperatures)
            {
                Console.WriteLine($"{temperature:F0}°.");
            }*/

            Dictionary<int, double> sortedTemperature = new Dictionary<int, double>();

            for (int i = 0; i < TemperatureData.Length; i++)
            {
                sortedTemperature.Add(i, TemperatureData[i]);
            }

            int[] days = new int[sortedTemperature.Count];
            double[] temperatures = new double[sortedTemperature.Count];

            for (int i = 0; i < days.Length; i++)
            {
                days[i] = i;
                temperatures[i] = sortedTemperature[i];
            }

            Array.Sort(temperatures, days);

            foreach (int day in days)
            {
                Console.WriteLine($"Dag {day + 1} - temperatur {sortedTemperature[day]}°");
            }


        }

        //Metod för att lista dagar där temperaturen är högre än användarens val.
        public void ListTemperaturesOverX(double threshold)
        {
            Console.WriteLine($"Här är alla temperaturer i {DataName} som är över {threshold}°");
            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] > threshold)
                {
                    Console.WriteLine($"Dag {i + 1}. Temperatur: {TemperatureData[i]:F0}°.");
                }
            }
        }

        //Metod för att ge dag och temperatur
        public void ListTemperatureDate(int dateIndex)
        {
            if (dateIndex >= 1 && dateIndex <= TemperatureData.Length)
            {
                //Om användaren skriver in den förstad dagen i månaden, så ska inte dagen innan skrivas ut.
                if (dateIndex != 1)
                {
                    Console.WriteLine($"Temperaturen för dagen {dateIndex - 1} är {TemperatureData[dateIndex - 2]:F0}°.");
                }
                else
                {
                    Console.WriteLine($"Det finns ingen dag innan {dateIndex}.");
                }
                Console.WriteLine($"Temperaturen för dagen {dateIndex} är {TemperatureData[dateIndex - 1]:F0}°.");

                //Om användaren skriver in den sista dagen i månaden, så ska inte dagen efter skrivas ut.
                if (dateIndex < TemperatureData.Length)
                {
                    Console.WriteLine($"Temperaturen för dagen {dateIndex + 1} är {TemperatureData[dateIndex]:F0}°.");
                }
                else
                {
                    Console.WriteLine($"Det finns ingen dag efter {dateIndex}.");
                }
            }
            else
            {
                Console.WriteLine("Du har skrivit en dag utanför spannet.");
            }
        }

        //Metod för att få fram den vanligaste temperaturen.
        public (List<double> Temperatures, int Frequency) GetMostFrequentTemperature()
        {
            int highestCount = 1;
            List<double> listOfTemperatures = new List<double>();

            //Loop för att få mest förekomande temperatur.
            foreach (double currentTemperature in TemperatureData)
            {
                int count = 0;

                foreach (double temperature in TemperatureData)
                {
                    if (temperature == currentTemperature)
                    {
                        count++;
                    }
                }
                if (count > highestCount)
                {
                    highestCount = count;
                }
            }

            //Loop för att checka alla mest förekommande temperaturer emot highest count.
            foreach (double currentTemperature in TemperatureData)
            {
                int count = 0;

                foreach (double temperature in TemperatureData)
                {
                    if (temperature == currentTemperature)
                    {
                        count++;
                    }

                    if (count >= highestCount && listOfTemperatures.Contains(currentTemperature) == false)
                    {
                        count = 0;
                        listOfTemperatures.Add(currentTemperature);
                    }
                }
            }

            return (listOfTemperatures, highestCount);
        }

    }

}
