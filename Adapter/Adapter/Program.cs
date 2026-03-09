namespace Adapter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LeagacyWeatherService leagacyWeatherService = new(new WeatherServiceAdapter(new()));
            leagacyWeatherService.getTemperature(1000, 12000);
            var leagacyWeatherService01 = new LeagacyWeatherService(new TestService());
            leagacyWeatherService01.getTemperature(1200, 120.30);
        }
    }
}
