using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal class WeatherServiceAdapter(ThirdPartyWeatherService thirdPartyWeatherService) : IWeatherServiceAdapter
    {

        public TemperatureData GetTemperature(double longitude, double latitude)
        {
            string? Data = thirdPartyWeatherService.getTemperature(ExtractCity(longitude, latitude), ExtractCountry(longitude, latitude));
            return convertData(Data);
        }
        private TemperatureData convertData(string data)
        {
            Console.WriteLine("Converting Data to JSON");
            Console.WriteLine(data);
            return new();
        }

        private string ExtractCity(double longitude, double lantidue)
        {
            return $"City";
        }
        private string ExtractCountry(double longitude, double lantidue)
        {
            return $"Country";
        }
    }
}
