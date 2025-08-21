using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace TwoButtons
{
    public class LocationService
    {
        private readonly HttpClient _httpClient;

        public LocationService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<(double latitude, double longitude, string location)> GetCurrentLocationAsync()
        {
            try
            {
                // For demo purposes, simulate getting location
                // In a real app, you might use IP geolocation or GPS
                return await GetLocationFromIpAsync();
            }
            catch (Exception ex)
            {
                // Fallback to a default location
                return (40.7128, -74.0060, "New York, USA"); // New York coordinates as fallback
            }
        }

        private async Task<(double latitude, double longitude, string location)> GetLocationFromIpAsync()
        {
            try
            {
                // Using ip-api.com for IP-based location (free service, no API key required)
                var response = await _httpClient.GetStringAsync("http://ip-api.com/json/");
                var locationData = JsonSerializer.Deserialize<IpApiResponse>(response, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (locationData != null && locationData.Status == "success" && locationData.Lat != 0 && locationData.Lon != 0)
                {
                    var city = locationData.City ?? "Unknown City";
                    var country = locationData.Country ?? "Unknown Country";
                    return (locationData.Lat, locationData.Lon, $"{city}, {country}");
                }
            }
            catch
            {
                // If IP location fails, return default location
                return (40.7128, -74.0060, "New York, USA");
            }

            // If we reach here, IP location didn't provide valid data
            return (40.7128, -74.0060, "New York, USA");
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }

    public class IpApiResponse
    {
        public string Status { get; set; }
        public string Country { get; set; }
        public string CountryCode { get; set; }
        public string Region { get; set; }
        public string RegionName { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
        public string Timezone { get; set; }
        public string Isp { get; set; }
        public string Org { get; set; }
        public string As { get; set; }
        public string Query { get; set; }
    }
}