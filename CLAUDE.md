# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a WPF (.NET 8) weather application called "TwoButtons" that displays a 5-day weather forecast with hourly details. The app automatically detects the user's location via IP geolocation and fetches weather data from the Open-Meteo API.

## Build and Run Commands

```bash
# Build the project
dotnet build

# Run the application
dotnet run

# Build for release
dotnet build --configuration Release

# Clean build artifacts
dotnet clean
```

## Architecture

The application follows a service-oriented architecture with clear separation of concerns:

- **MainWindow.xaml/cs**: Main UI window containing the 5-day forecast display with collapsible hourly forecasts
- **WeatherService.cs**: Handles API communication with Open-Meteo weather service
- **LocationService.cs**: IP-based geolocation using ip-api.com service
- **WeatherModels.cs**: Data models for weather API responses and internal data structures
- **App.xaml/cs**: Application entry point and resource definitions

### Key Components

- **Weather Data Flow**: LocationService → WeatherService → UI Updates
- **API Integration**: Uses Open-Meteo (free, no API key) for weather data and ip-api.com for location
- **UI Structure**: ScrollViewer with 5 gradient-colored forecast cards, each with expandable hourly forecasts
- **Error Handling**: Graceful fallback to New York coordinates and error states for failed API calls

### UI Features

- Responsive gradient backgrounds for each forecast day
- Custom scrollbar styling for better visual integration
- Current hour highlighting in hourly forecasts
- Automatic date formatting (Today/Tomorrow/Day names)
- Weather icon mapping from numeric codes to emoji

## Project Structure

- Single WPF application project targeting .NET 8
- No external dependencies beyond System.Net.Http and System.Text.Json
- Uses built-in WPF styling and effects for visual appeal