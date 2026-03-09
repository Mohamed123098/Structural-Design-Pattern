

namespace Adapter
{
    internal class LeagacyWeatherService(IWeatherServiceAdapter weatherServiceAdapter)
    {
       public TemperatureData getTemperature(double longitude,double lantidue)
        {
           return weatherServiceAdapter.GetTemperature(longitude, lantidue);
        }

       
    }
}
