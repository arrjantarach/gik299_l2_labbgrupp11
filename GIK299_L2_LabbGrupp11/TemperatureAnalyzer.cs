using System;
using System.Collections.Generic;
using System.Text;

namespace GIK299_L2_LabbGrupp11
{
    internal class TemperatureAnalyzer
    {
        double[] TemperatureData;

        public TemperatureAnalyzer(double[] temperatureData)
        {
            TemperatureData = temperatureData;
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
    }
}
