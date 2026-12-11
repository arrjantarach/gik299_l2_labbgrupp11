using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_L2_LabbGrupp11
{
    public class TemperatureAnalyzer
    {
        public double[] TemperatureData { get; set; }
        public string DataName { get; private set; }

        public TemperatureAnalyzer(double[] temperatureData, string dataName)
        {
            TemperatureData = temperatureData;
            DataName = dataName;
        }


       

        //Metod för att lista alla temperaturer.
        public void ListAllTemperatures()
        {
            int i = 0;
            foreach (double temperatureValue in TemperatureData)
            {
                Console.WriteLine($"Dag {i + 1}: {temperatureValue:F0}");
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

            List<int> days = new List<int>();


            //Ta reda på högsta temperatur.

            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] >= highestTemperature)
                {
                    highestTemperature = TemperatureData[i];
                }
            }

            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] >= highestTemperature)
                {
                    days.Add(i);
                }
            }

            string daysText = "";
            for (int i = 0; i < days.Count; i++)
            {
                if (i == days.Count -1)
                {
                    daysText += $"{days[i] +1 }";
                }
                else
                {
                    daysText += $"{days[i] + 1}, ";
                }
            }
            

                Console.WriteLine($"Den högsta temperaturen var dag: {daysText} med temperaturen {highestTemperature:F0} grader.");
        }



        //Metod för lägsta temperatur.
        public void ListLowestTemperature()
        {
            double lowestTemperature = 100;

            List<int> days = new List<int>();

            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] <= lowestTemperature)
                {
                    lowestTemperature = TemperatureData[i];

                }
            }

            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] <= lowestTemperature)
                {

                    days.Add(i);
                }

            }


            string daysText = "";
            for (int i = 0; i < days.Count; i++)
            {
                if (i == days.Count -1)
                {
                    daysText += $"{days[i] + 1}";
                }
                else
                {
                    daysText += $"{days[i] + 1}, ";
                }
            }

            Console.WriteLine($"Den lägsta temperaturen vad dag: {daysText} med temperaturen: {lowestTemperature:F0} grader");
        }

        //Metod för att få fram medianen.
        public double GetMedianTemperature()
        {
            double[] sortedTemperature = TemperatureData;
            Array.Sort(sortedTemperature);
            //Udda nummer
            if (sortedTemperature.Length % 2 == 1)
            {
                int medianIndex = Convert.ToInt32(sortedTemperature.Length / 2);
                double medianTemperature = sortedTemperature[medianIndex];
                return medianTemperature;
            }
            //Jämnt nummer
            else
            {
                int upperMedianIndex = sortedTemperature.Length / 2;
                int lowerMedianIndex = upperMedianIndex - 1;


                double upperTemperature = sortedTemperature[upperMedianIndex];
                double lowerTemperature = sortedTemperature[lowerMedianIndex];

                double medianTemperature = (upperTemperature + lowerTemperature) / 2;

                return medianTemperature;

            }

        }

        //Metod för att sortera temperaturerna.
        public void ListSortedTemperatures()
        {
            double[] sortedTemperatures = (double[])TemperatureData.Clone();
            Array.Sort(sortedTemperatures);

            foreach (double temperature in sortedTemperatures)
            {
                Console.WriteLine($"{temperature:F0} grader.");
            }
        }

        //Metod för dagar där temperaturen är över x
        public void ListTemperaturesOverX(double threshold)
        {
            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] > threshold)
                {
                    Console.WriteLine($"Dag {i + 1}. Temperatur: {TemperatureData[i]:F0}");
                }
            }
        }

        //Metod för att ge dag och temperatur
        public void ListTemperatureDate(int dateIndex)
        {
            if (dateIndex >= 1 && dateIndex <= TemperatureData.Length)
            {
                if (dateIndex != 1)
                {
                    Console.WriteLine($"Temperaturen för dagen {dateIndex - 1} är {TemperatureData[dateIndex - 2]:F0}");
                }
                Console.WriteLine($"Temperaturen för dagen {dateIndex} är {TemperatureData[dateIndex - 1]:F0}");

                if (dateIndex < TemperatureData.Length)
                {
                    Console.WriteLine($"Temperaturen för dagen {dateIndex + 1} är {TemperatureData[dateIndex]:F0}");

                }
            }
            else
            {
                Console.WriteLine("Du har skrivit en dag utanför spannet.");
            }
        }

        //Metod för att få fram den vanligaste temperaturen.
        public (List<double> Temperatures, int Count) GetMostFrequentTemperature()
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
            
            //Loop för att checka alla mest förekommande tempratureer emot highest count.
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
        #endregion
    }

}
