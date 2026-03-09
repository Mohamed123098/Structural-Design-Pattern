using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal class ThirdPartyWeatherService
    {
        public string getTemperature(string city, string country)
        {
            return $"Temperature of {city} and {country} : 42";
        }
    }
}
