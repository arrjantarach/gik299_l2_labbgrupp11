namespace GIK299_L2_LabbGrupp11;

class Program
{
    static void Main(string[] args)
    {
        double[] mayTemperatureData =
        {
            12.4, 9.7, 14.2, 11.6, 8.3, 10.1, 13.8,
            15.6, 12.9, 10.4, 14.7, 17.2, 16.5, 13.1,
            11.8, 15.3, 18.6, 20.1, 17.4, 14.9, 12.6,
            16.8, 19.3, 21.5, 18.2, 15.7, 13.4, 17.9,
            20.6, 22.3, 18.7
        };
        TemperatureAnalyzer temperature = new TemperatureAnalyzer(mayTemperatureData, "Maj");


        //temperature.GetTemperatureDate(temperature.TemperatureData.Length);
        //temperature.GetTemperaturesOverX(15);
        //temperature.GetSortedTemperatures();
        //Console.WriteLine($"Mediantemperaturen för {temperature.DataName} är: {temperature.GetMedianTemperature()}");
        //temperature.GetLowestTemperature();
        //temperature.GetHighestTemperature();
        //temperature.ListAllTemperatures();
        //Console.WriteLine($"Medeltemperatur: {temperature.GetAverageTemperature().ToString("F2")}");



      
    }
}
