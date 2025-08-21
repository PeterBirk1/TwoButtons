using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TwoButtons
{
    public partial class MainWindow : Window
    {
        private WeatherService _weatherService;
        private LocationService _locationService;

        public MainWindow()
        {
            InitializeComponent();
            _weatherService = new WeatherService();
            _locationService = new LocationService();
            
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadWeatherDataAsync();
        }

        private async Task LoadWeatherDataAsync()
        {
            try
            {
                // Set current date
                CurrentDateText.Text = DateTime.Now.ToString("MMMM dd, yyyy");

                // Get location
                LocationText.Text = "Getting your location...";
                var (latitude, longitude, location) = await _locationService.GetCurrentLocationAsync();
                LocationText.Text = location;

                // Get weather forecast
                var forecast = await _weatherService.GetForecastAsync(latitude, longitude);

                // Update UI with forecast data
                UpdateForecastUI(forecast);
            }
            catch (Exception ex)
            {
                LocationText.Text = "Weather Unavailable";
                // Show error message in the first day card
                Day1Desc.Text = "Unable to load weather data";
            }
        }

        private void UpdateForecastUI(WeatherForecast forecast)
        {
            var dayElements = new[]
            {
                new { Date = Day1Date, Desc = Day1Desc, Icon = Day1Icon, High = Day1High, Low = Day1Low, HourlyPanel = Day1HourlyPanel },
                new { Date = Day2Date, Desc = Day2Desc, Icon = Day2Icon, High = Day2High, Low = Day2Low, HourlyPanel = Day2HourlyPanel },
                new { Date = Day3Date, Desc = Day3Desc, Icon = Day3Icon, High = Day3High, Low = Day3Low, HourlyPanel = Day3HourlyPanel },
                new { Date = Day4Date, Desc = Day4Desc, Icon = Day4Icon, High = Day4High, Low = Day4Low, HourlyPanel = Day4HourlyPanel },
                new { Date = Day5Date, Desc = Day5Desc, Icon = Day5Icon, High = Day5High, Low = Day5Low, HourlyPanel = Day5HourlyPanel }
            };

            for (int i = 0; i < Math.Min(forecast.Days.Count, dayElements.Length); i++)
            {
                var day = forecast.Days[i];
                var elements = dayElements[i];

                // Set date text
                if (i == 0)
                    elements.Date.Text = "Today";
                else if (i == 1)
                    elements.Date.Text = "Tomorrow";
                else
                    elements.Date.Text = day.Date.ToString("dddd");

                // Set weather info
                elements.Desc.Text = day.Description;
                elements.Icon.Text = day.Icon;
                elements.High.Text = $"{day.HighTemp:F0}°";
                elements.Low.Text = $"{day.LowTemp:F0}°";

                // Populate hourly forecast
                PopulateHourlyForecast(elements.HourlyPanel, day.HourlyForecasts, i == 0); // Pass true for today (first day)
            }
        }

        private void PopulateHourlyForecast(StackPanel hourlyPanel, List<HourlyForecast> hourlyForecasts, bool isToday = false)
        {
            hourlyPanel.Children.Clear();
            hourlyPanel.Margin = new Thickness(0, 0, 0, 15); // Add bottom margin to create space above scrollbar

            var currentHour = DateTime.Now.Hour;

            foreach (var hourly in hourlyForecasts)
            {
                bool isCurrentHour = isToday && hourly.Hour.Hour == currentHour;
                
                var hourlyItem = new Border
                {
                    Background = isCurrentHour ? 
                        new SolidColorBrush(Color.FromArgb(200, 255, 215, 0)) : // Bright gold background for current hour
                        new SolidColorBrush(Color.FromArgb(120, 255, 255, 255)), // Normal white background
                    BorderBrush = isCurrentHour ?
                        new SolidColorBrush(Color.FromArgb(255, 255, 165, 0)) : // Orange border for current hour
                        new SolidColorBrush(Color.FromArgb(80, 255, 255, 255)), // Normal subtle border
                    BorderThickness = isCurrentHour ? new Thickness(2) : new Thickness(1), // Thicker border for current hour
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(8),
                    Margin = new Thickness(0, 0, 8, 0),
                    Width = 60
                };

                // Add enhanced drop shadow for current hour
                if (isCurrentHour)
                {
                    hourlyItem.Effect = new System.Windows.Media.Effects.DropShadowEffect
                    {
                        Color = Colors.Orange,
                        Direction = 315,
                        ShadowDepth = 4,
                        Opacity = 0.6,
                        BlurRadius = 8
                    };
                }

                var hourlyContent = new StackPanel
                {
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                // Time
                var timeText = new TextBlock
                {
                    Text = hourly.Hour.ToString("HH:mm"),
                    FontSize = 11,
                    Foreground = Brushes.Black, // Changed to black for better contrast
                    HorizontalAlignment = HorizontalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };

                // Weather icon
                var iconText = new TextBlock
                {
                    Text = hourly.Icon,
                    FontSize = 18,
                    Foreground = Brushes.Black, // Changed to black for better contrast
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 3, 0, 2)
                };

                // Temperature
                var tempText = new TextBlock
                {
                    Text = $"{hourly.Temperature:F0}°",
                    FontSize = 12,
                    Foreground = Brushes.Black, // Changed to black for better contrast
                    HorizontalAlignment = HorizontalAlignment.Center,
                    FontWeight = FontWeights.Bold
                };

                hourlyContent.Children.Add(timeText);
                hourlyContent.Children.Add(iconText);
                hourlyContent.Children.Add(tempText);

                hourlyItem.Child = hourlyContent;
                hourlyPanel.Children.Add(hourlyItem);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _weatherService?.Dispose();
            _locationService?.Dispose();
            base.OnClosed(e);
        }
    }
}