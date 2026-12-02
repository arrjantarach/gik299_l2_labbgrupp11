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

        //Metoder

        //Metod för lista för alla temperaturer.
        public void ListAllTemperatures()
        {
            int i = 0;
            foreach (double temperatureValue in TemperatureData)
            {
                Console.WriteLine($"Dag {i + 1}: {temperatureValue}");
                i++;

            }
        }
        //Metod för medeltemperaturen.
        public double GetAverageTemperature()
        {
            double allTemperatures = 0;
            foreach (double temperatureValue in TemperatureData)
            {
                allTemperatures += temperatureValue;
            }

            return allTemperatures / TemperatureData.Length;
        }
        //Metod för högsta temperatur.
        public void GetHighestTemperature()
        {
            double highestTemperature = 0;
            int day = 0;

            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] > highestTemperature)
                {
                    highestTemperature = TemperatureData[i];
                    day = i;
                }
            }
            Console.WriteLine($"Den högsta temperaturen var dag: {day + 1} med temperaturen {highestTemperature:F1} grader.");
        }

        //Metod för lägsta temperatur.
        public void GetLowestTemperature()
        {
            double lowestTemperature = 100;
            int day = 0;

            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] < lowestTemperature)
                {
                    lowestTemperature = TemperatureData[i];
                    day = i;
                }
            }
            Console.WriteLine($"Den lägsta temperaturen vad dag: {day + 1} med temperaturen: {lowestTemperature:F1} grader");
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
        public void GetSortedTemperatures()
        {
            double[] sortedTemperatures = TemperatureData;
            Array.Sort(sortedTemperatures);

            foreach (double temperature in sortedTemperatures)
            {
                Console.WriteLine($"{temperature} grader.");
            }
        }

        //Metod för dagar där temperaturen är över x
        public void GetTemperaturesOverX(double threshold)
        {
            for (int i = 0; i < TemperatureData.Length; i++)
            {
                if (TemperatureData[i] > threshold)
                {
                    Console.WriteLine($"Dag {i + 1}. Temperatur: {TemperatureData[i]}");
                }
            }
        }

        //Metod för att ge dag och temperatur
        public void GetTemperatureDate(int dateIndex)
        {
            if (dateIndex >= 1 && dateIndex <= TemperatureData.Length)
            {
                if (dateIndex != 1)
                {
                    Console.WriteLine($"Temperaturen för dagen {dateIndex -1} är {TemperatureData[dateIndex - 2]}");
                }
                Console.WriteLine($"Temperaturen för dagen {dateIndex} är {TemperatureData[dateIndex-1]}");
                
                if (dateIndex < TemperatureData.Length)
                {
                Console.WriteLine($"Temperaturen för dagen {dateIndex+1} är {TemperatureData[dateIndex]}");

                }
            }
            else
            {
                Console.WriteLine("Du har skrivit en dag utanför spannet.");
            }
        }

        //Metod för att få fram den vanligaste temperaturen.
    }

}
