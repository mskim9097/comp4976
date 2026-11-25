using System;

namespace WeatherAgent.Tools;

public static class WeatherTools
{
    public static string GetWeather(string city)
    {
        return $"{city}: 12°C, Cloudy";
    }
}
