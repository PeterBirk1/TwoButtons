using System;
using System.Collections.Generic;

namespace TwoButtons
{
    public class WeatherForecast
    {
        public string Location { get; set; }
        public List<DayForecast> Days { get; set; } = new List<DayForecast>();
    }

    public class DayForecast
    {
        public DateTime Date { get; set; }
        public double HighTemp { get; set; }
        public double LowTemp { get; set; }
        public string Description { get; set; }
        public string WeatherCode { get; set; }
        public string Icon { get; set; }
        public List<HourlyForecast> HourlyForecasts { get; set; } = new List<HourlyForecast>();
    }

    public class HourlyForecast
    {
        public DateTime Hour { get; set; }
        public double Temperature { get; set; }
        public string Description { get; set; }
        public string WeatherCode { get; set; }
        public string Icon { get; set; }
    }

    public class WeatherApiResponse
    {
        public Current current { get; set; }
        public Forecast forecast { get; set; }
        public Location location { get; set; }
    }

    public class Current
    {
        public double temp_c { get; set; }
        public double temp_f { get; set; }
        public Condition condition { get; set; }
    }

    public class Forecast
    {
        public List<Forecastday> forecastday { get; set; }
    }

    public class Forecastday
    {
        public string date { get; set; }
        public Day day { get; set; }
    }

    public class Day
    {
        public double maxtemp_c { get; set; }
        public double maxtemp_f { get; set; }
        public double mintemp_c { get; set; }
        public double mintemp_f { get; set; }
        public Condition condition { get; set; }
    }

    public class Condition
    {
        public string text { get; set; }
        public string icon { get; set; }
        public int code { get; set; }
    }

    public class Location
    {
        public string name { get; set; }
        public string region { get; set; }
        public string country { get; set; }
        public double lat { get; set; }
        public double lon { get; set; }
    }

    // Open-Meteo API Response Models
    public class OpenMeteoResponse
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Generationtime_ms { get; set; }
        public int Utc_offset_seconds { get; set; }
        public string Timezone { get; set; }
        public string Timezone_abbreviation { get; set; }
        public double Elevation { get; set; }
        public DailyUnits Daily_units { get; set; }
        public Daily Daily { get; set; }
        public HourlyUnits Hourly_units { get; set; }
        public Hourly Hourly { get; set; }
    }

    public class DailyUnits
    {
        public string Time { get; set; }
        public string Temperature_2m_max { get; set; }
        public string Temperature_2m_min { get; set; }
        public string Weathercode { get; set; }
    }

    public class Daily
    {
        public List<string> Time { get; set; }
        public List<double> Temperature_2m_max { get; set; }
        public List<double> Temperature_2m_min { get; set; }
        public List<int> Weathercode { get; set; }
    }

    public class HourlyUnits
    {
        public string Time { get; set; }
        public string Temperature_2m { get; set; }
        public string Weathercode { get; set; }
    }

    public class Hourly
    {
        public List<string> Time { get; set; }
        public List<double> Temperature_2m { get; set; }
        public List<int> Weathercode { get; set; }
    }
}