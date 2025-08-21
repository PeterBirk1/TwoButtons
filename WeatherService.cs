using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Globalization;

namespace TwoButtons
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private const string BASE_URL = "https://api.open-meteo.com/v1";

        public WeatherService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<WeatherForecast> GetForecastAsync(double latitude, double longitude)
        {
            try
            {
                var url = $"{BASE_URL}/forecast?latitude={latitude:F4}&longitude={longitude:F4}&daily=temperature_2m_max,temperature_2m_min,weathercode&hourly=temperature_2m,weathercode&timezone=auto&forecast_days=5";
                var response = await _httpClient.GetStringAsync(url);
                var weatherData = JsonSerializer.Deserialize<OpenMeteoResponse>(response, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (weatherData?.Daily != null && weatherData?.Hourly != null)
                {
                    return ConvertToWeatherForecast(weatherData, $"{latitude:F2}, {longitude:F2}");
                }
            }
            catch (Exception ex)
            {
                // Return error forecast instead of mock data
                return GetErrorWeatherData("Weather data unavailable");
            }

            // Return error if no valid data
            return GetErrorWeatherData("Weather data unavailable");
        }

        public async Task<WeatherForecast> GetForecastByLocationAsync(string location)
        {
            try
            {
                // This method would need geocoding to convert location string to coordinates
                // For now, return error since we don't support location string input
                return GetErrorWeatherData("Location-based weather not supported");
            }
            catch (Exception ex)
            {
                // Return error instead of mock data
                return GetErrorWeatherData("Weather data unavailable");
            }
        }

        private WeatherForecast ConvertToWeatherForecast(OpenMeteoResponse weatherData, string location)
        {
            var forecast = new WeatherForecast
            {
                Location = location,
                Days = new List<DayForecast>()
            };

            for (int i = 0; i < weatherData.Daily.Time.Count && i < 5; i++)
            {
                var dayDate = DateTime.Parse(weatherData.Daily.Time[i]);
                var day = new DayForecast
                {
                    Date = dayDate,
                    HighTemp = weatherData.Daily.Temperature_2m_max[i],
                    LowTemp = weatherData.Daily.Temperature_2m_min[i],
                    WeatherCode = weatherData.Daily.Weathercode[i].ToString(),
                    Description = GetWeatherDescription(weatherData.Daily.Weathercode[i]),
                    Icon = GetWeatherIcon(weatherData.Daily.Weathercode[i]),
                    HourlyForecasts = GetHourlyForecastsForDay(weatherData.Hourly, dayDate)
                };

                forecast.Days.Add(day);
            }

            return forecast;
        }

        private List<HourlyForecast> GetHourlyForecastsForDay(Hourly hourlyData, DateTime targetDate)
        {
            var hourlyForecasts = new List<HourlyForecast>();

            for (int i = 0; i < hourlyData.Time.Count; i++)
            {
                var hourTime = DateTime.Parse(hourlyData.Time[i]);
                
                // Only include hours for the target date
                if (hourTime.Date == targetDate.Date)
                {
                    var hourlyForecast = new HourlyForecast
                    {
                        Hour = hourTime,
                        Temperature = hourlyData.Temperature_2m[i],
                        WeatherCode = hourlyData.Weathercode[i].ToString(),
                        Description = GetWeatherDescription(hourlyData.Weathercode[i]),
                        Icon = GetWeatherIcon(hourlyData.Weathercode[i])
                    };

                    hourlyForecasts.Add(hourlyForecast);
                }
            }

            return hourlyForecasts;
        }

        private string GetWeatherDescription(int weatherCode)
        {
            return weatherCode switch
            {
                0 => "Clear sky",
                1 => "Mainly clear",
                2 => "Partly cloudy",
                3 => "Overcast",
                45 => "Fog",
                48 => "Depositing rime fog",
                51 => "Light drizzle",
                53 => "Moderate drizzle",
                55 => "Dense drizzle",
                56 => "Light freezing drizzle",
                57 => "Dense freezing drizzle",
                61 => "Slight rain",
                63 => "Moderate rain",
                65 => "Heavy rain",
                66 => "Light freezing rain",
                67 => "Heavy freezing rain",
                71 => "Slight snow fall",
                73 => "Moderate snow fall",
                75 => "Heavy snow fall",
                77 => "Snow grains",
                80 => "Slight rain showers",
                81 => "Moderate rain showers",
                82 => "Violent rain showers",
                85 => "Slight snow showers",
                86 => "Heavy snow showers",
                95 => "Thunderstorm",
                96 => "Thunderstorm with slight hail",
                99 => "Thunderstorm with heavy hail",
                _ => "Unknown"
            };
        }

        private string GetWeatherIcon(int weatherCode)
        {
            return weatherCode switch
            {
                0 or 1 => "☀️", // Clear/Mainly clear
                2 => "⛅", // Partly cloudy
                3 => "☁️", // Overcast
                45 or 48 => "🌫️", // Fog
                51 or 53 or 55 or 56 or 57 => "🌦️", // Drizzle
                61 or 63 or 65 or 66 or 67 => "🌧️", // Rain
                71 or 73 or 75 or 77 or 85 or 86 => "❄️", // Snow
                80 or 81 or 82 => "🌦️", // Rain showers
                95 or 96 or 99 => "⛈️", // Thunderstorm
                _ => "🌤️" // Default
            };
        }

        private WeatherForecast GetErrorWeatherData(string errorMessage)
        {
            var forecast = new WeatherForecast
            {
                Location = errorMessage,
                Days = new List<DayForecast>()
            };

            var today = DateTime.Today;

            for (int i = 0; i < 5; i++)
            {
                var day = new DayForecast
                {
                    Date = today.AddDays(i),
                    HighTemp = 0,
                    LowTemp = 0,
                    Description = "Unable to load weather",
                    WeatherCode = "error",
                    Icon = "❌"
                };

                forecast.Days.Add(day);
            }

            return forecast;
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}