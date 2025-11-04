using AutoMapper;
using Avalia.Urdal.API.Models; // Adjust the namespace as needed
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{

    public class GoogleServices : IGoogleServices
    {
        private readonly IDBRepository<GoogleConfiguration> _googleConfigRepository;

        private static readonly HttpClient _httpClient = new HttpClient();
        private GoogleConfiguration _config;
        private string _apiKey;

        public GoogleServices (IDBRepository<GoogleConfiguration> googleConfigRepository)
        {
            _googleConfigRepository = googleConfigRepository;
        }

        private async Task EnsureConfigLoaded()
        {
            if (_config == null)
            {
                _config = await _googleConfigRepository.GetSingle(x => x.Id != 0);
                if (_config == null)
                    throw new Exception("GoogleServices configuration not found.");
                _apiKey = _config.ApiKey;
                if (string.IsNullOrWhiteSpace(_apiKey))
                    throw new Exception("GoogleServices configuration is incomplete.");
            }
        }

        public async Task<decimal> GetDistanceInKilometers(string originAddress, string destinationAddress)
        {
            await EnsureConfigLoaded();

            if (string.IsNullOrWhiteSpace(originAddress))
                throw new ArgumentException("Origin address cannot be null or empty", nameof(originAddress));

            if (string.IsNullOrWhiteSpace(destinationAddress))
                throw new ArgumentException("Destination address cannot be null or empty", nameof(destinationAddress));

            // Geocode both addresses to get coordinates
            (decimal originLat, decimal originLng) = await GeocodeAsync(originAddress);
            (decimal destLat, decimal destLng) = await GeocodeAsync(destinationAddress);

            // Calculate distance using Google's spherical geometry calculation
            decimal distanceInKm = await ComputeDistanceBetweenAsync(originLat, originLng, destLat, destLng);

            return distanceInKm;
        }

        /// <summary>
        /// Uses Google Maps Geometry API to compute the distance between two coordinates
        /// This uses Google's spherical geometry calculations (similar to their JavaScript library)
        /// Returns distance in kilometers
        /// </summary>
        private async Task<decimal> ComputeDistanceBetweenAsync(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
        {
            string url = $"https://maps.googleapis.com/maps/api/distancematrix/json?origins={lat1},{lon1}&destinations={lat2},{lon2}&mode=walking&key={_apiKey}";

            HttpResponseMessage response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string jsonResponse = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(jsonResponse);

            JsonElement root = doc.RootElement;
            string status = root.GetProperty("status").GetString();

            if (status != "OK")
            {
                // Fallback to Haversine if API fails (already in kilometers)
                return CalculateHaversineDistance(lat1, lon1, lat2, lon2);
            }

            JsonElement rows = root.GetProperty("rows");
            if (rows.GetArrayLength() == 0)
            {
                return CalculateHaversineDistance(lat1, lon1, lat2, lon2);
            }

            JsonElement elements = rows[0].GetProperty("elements");
            if (elements.GetArrayLength() == 0)
            {
                return CalculateHaversineDistance(lat1, lon1, lat2, lon2);
            }

            JsonElement element = elements[0];
            string elementStatus = element.GetProperty("status").GetString();

            if (elementStatus != "OK")
            {
                return CalculateHaversineDistance(lat1, lon1, lat2, lon2);
            }

            JsonElement distance = element.GetProperty("distance");
            decimal distanceInMeters = distance.GetProperty("value").GetDecimal();
            return distanceInMeters / 1000m; // Convert meters to kilometers
        }

        /// <summary>
        /// Fallback: Calculates the distance using Haversine formula (straight-line distance)
        /// This is used if the Google API call fails
        /// </summary>
        private decimal CalculateHaversineDistance(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
        {
            const double R = 6371; // Earth's radius in kilometers

            double lat1Rad = DegreesToRadians((double)lat1);
            double lon1Rad = DegreesToRadians((double)lon1);
            double lat2Rad = DegreesToRadians((double)lat2);
            double lon2Rad = DegreesToRadians((double)lon2);

            double dLat = lat2Rad - lat1Rad;
            double dLon = lon2Rad - lon1Rad;

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            double distance = R * c;

            return (decimal)distance;
        }

        private double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }

        private async Task<(decimal Lat, decimal Lng)> GeocodeAsync(string address)
        {
            string url = $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(address)}&key={_apiKey}";

            HttpResponseMessage response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string jsonResponse = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(jsonResponse);

            JsonElement root = doc.RootElement;
            string status = root.GetProperty("status").GetString();

            if (status != "OK")
            {
                throw new Exception($"Geocoding error: {status}");
            }

            JsonElement results = root.GetProperty("results");
            if (results.GetArrayLength() == 0)
            {
                throw new Exception("No geocoding results found.");
            }

            JsonElement location = results[0].GetProperty("geometry").GetProperty("location");
            decimal lat = location.GetProperty("lat").GetDecimal();
            decimal lng = location.GetProperty("lng").GetDecimal();

            return (lat, lng);
        }
    }
}