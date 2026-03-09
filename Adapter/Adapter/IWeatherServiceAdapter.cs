using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal interface IWeatherServiceAdapter
    {
        TemperatureData GetTemperature(double longitude, double latitude);
    }
}
