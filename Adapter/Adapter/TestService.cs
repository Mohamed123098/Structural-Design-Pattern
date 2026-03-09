using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal class TestService : IWeatherServiceAdapter
    {
        public TemperatureData GetTemperature(double longitude, double latitude)
        {
            Console.WriteLine("IN Testing Service");
            return new TemperatureData();
        }
    }
}
