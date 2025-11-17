using AutoMapper;
using Avalia.Urdal.API.Models;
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

        public GoogleServices(IDBRepository<GoogleConfiguration> googleConfigRepository)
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

            // Validate addresses first
            string validatedOrigin = await ValidateAndFormatAddressAsync(originAddress);
            string validatedDestination = await ValidateAndFormatAddressAsync(destinationAddress);

            if (validatedOrigin == "INVALID_ADDRESS" || validatedDestination == "INVALID_ADDRESS")
            {
                return 0;
            }

            // Geocode both addresses to get coordinates
            (decimal originLat, decimal originLng) = await GeocodeAsync(validatedOrigin);
            (decimal destLat, decimal destLng) = await GeocodeAsync(validatedDestination);

            // Try Routes API first (most accurate)
            decimal? distanceInKm = await TryGetDistanceFromRoutesApiAsync(originLat, originLng, destLat, destLng);
            if (distanceInKm.HasValue)
            {
                return distanceInKm.Value;
            }

            // Fall back to Distance Matrix API
            distanceInKm = await TryGetDistanceFromDistanceMatrixAsync(originLat, originLng, destLat, destLng);
            if (distanceInKm.HasValue)
            {
                return distanceInKm.Value;
            }

            // Final fallback: Haversine calculation
            return CalculateHaversineDistance(originLat, originLng, destLat, destLng);
        }

        /// <summary>
        /// Validates and formats an address using Google Address Validation API
        /// Returns the formatted address if valid, throws exception if invalid
        /// </summary>
        private async Task<string> ValidateAndFormatAddressAsync(string address)
        {
            try
            {
                string url = "https://addressvalidation.googleapis.com/v1:validateAddress";

                var requestBody = new
                {
                    address = new
                    {
                        addressLines = new[] { address }
                    },
                    enableUspsCass = false
                };

                string jsonContent = System.Text.Json.JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Content = content;
                request.Headers.Add("X-Goog-Api-Key", _apiKey);

                HttpResponseMessage response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    // If validation fails, return original address
                    return address;
                }

                string jsonResponse = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(jsonResponse);

                JsonElement root = doc.RootElement;

                // Check if result exists
                if (!root.TryGetProperty("result", out JsonElement result))
                {
                    return address;
                }

                // Check verdict
                if (result.TryGetProperty("verdict", out JsonElement verdict))
                {
                    // Check if address is complete and valid
                    bool hasUnconfirmedComponents = verdict.TryGetProperty("hasUnconfirmedComponents", out JsonElement unconfirmed)
                        && unconfirmed.GetBoolean();
                    bool hasInferredComponents = verdict.TryGetProperty("hasInferredComponents", out JsonElement inferred)
                        && inferred.GetBoolean();
                    bool hasReplacedComponents = verdict.TryGetProperty("hasReplacedComponents", out JsonElement replaced)
                        && replaced.GetBoolean();

                    // Get validation granularity
                    string validationGranularity = verdict.TryGetProperty("validationGranularity", out JsonElement granularity)
                        ? granularity.GetString()
                        : "GRANULARITY_UNSPECIFIED";

                    // If address has serious issues, throw exception
                    if (validationGranularity == "GRANULARITY_UNSPECIFIED" ||
                        validationGranularity == "OTHER")
                    {
                        return "INVALID_ADDRESS";
                        // throw new Exception($"Address validation failed: Address is too vague or invalid - '{address}'");
                    }

                    // Warn but continue if address has minor issues
                    if (hasUnconfirmedComponents || hasInferredComponents || hasReplacedComponents)
                    {
                        // Log warning but continue with formatted address
                        Console.WriteLine($"Warning: Address has unconfirmed/inferred components: '{address}'");
                    }
                }

                // Get formatted address
                if (result.TryGetProperty("address", out JsonElement addressResult))
                {
                    if (addressResult.TryGetProperty("formattedAddress", out JsonElement formattedAddress))
                    {
                        return formattedAddress.GetString();
                    }
                }

                // If no formatted address found, return original
                return address;
            }
            catch (Exception ex)
            {
                // If validation API fails completely, throw exception
                throw new Exception($"Address validation error for '{address}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Attempts to get distance using Google Routes API (v2)
        /// Returns null if the API call fails or returns an error
        /// </summary>
        private async Task<decimal?> TryGetDistanceFromRoutesApiAsync(decimal originLat, decimal originLng, decimal destLat, decimal destLng)
        {
            try
            {
                string url = "https://routes.googleapis.com/directions/v2:computeRoutes";

                var requestBody = new
                {
                    origin = new
                    {
                        location = new
                        {
                            latLng = new
                            {
                                latitude = originLat,
                                longitude = originLng
                            }
                        }
                    },
                    destination = new
                    {
                        location = new
                        {
                            latLng = new
                            {
                                latitude = destLat,
                                longitude = destLng
                            }
                        }
                    },
                    travelMode = "DRIVE",
                    routingPreference = "ROUTING_PREFERENCE_UNSPECIFIED",
                    computeAlternativeRoutes = false,
                    languageCode = "en-US",
                    units = "METRIC"
                };

                string jsonContent = System.Text.Json.JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Content = content;
                request.Headers.Add("X-Goog-Api-Key", _apiKey);
                request.Headers.Add("X-Goog-FieldMask", "routes.distanceMeters,routes.duration");

                HttpResponseMessage response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                string jsonResponse = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(jsonResponse);

                JsonElement root = doc.RootElement;

                if (!root.TryGetProperty("routes", out JsonElement routes) || routes.GetArrayLength() == 0)
                {
                    return null;
                }

                JsonElement firstRoute = routes[0];
                if (!firstRoute.TryGetProperty("distanceMeters", out JsonElement distanceMeters))
                {
                    return null;
                }

                decimal distanceInMeters = distanceMeters.GetDecimal();
                return distanceInMeters / 1000m; // Convert to kilometers
            }
            catch (Exception)
            {
                // If Routes API fails, return null to trigger fallback
                return null;
            }
        }

        /// <summary>
        /// Attempts to get distance using Google Distance Matrix API
        /// Returns null if the API call fails or returns an error
        /// </summary>
        private async Task<decimal?> TryGetDistanceFromDistanceMatrixAsync(decimal originLat, decimal originLng, decimal destLat, decimal destLng)
        {
            try
            {
                string url = $"https://maps.googleapis.com/maps/api/distancematrix/json?origins={originLat},{originLng}&destinations={destLat},{destLng}&mode=walking&key={_apiKey}";

                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                string jsonResponse = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(jsonResponse);

                JsonElement root = doc.RootElement;
                string status = root.GetProperty("status").GetString();

                if (status != "OK")
                {
                    return null;
                }

                JsonElement rows = root.GetProperty("rows");
                if (rows.GetArrayLength() == 0)
                {
                    return null;
                }

                JsonElement elements = rows[0].GetProperty("elements");
                if (elements.GetArrayLength() == 0)
                {
                    return null;
                }

                JsonElement element = elements[0];
                string elementStatus = element.GetProperty("status").GetString();

                if (elementStatus != "OK")
                {
                    return null;
                }

                JsonElement distance = element.GetProperty("distance");
                decimal distanceInMeters = distance.GetProperty("value").GetDecimal();
                return distanceInMeters / 1000m; // Convert meters to kilometers
            }
            catch (Exception)
            {
                // If Distance Matrix API fails, return null to trigger fallback
                return null;
            }
        }

        /// <summary>
        /// Fallback: Calculates the distance using Haversine formula (straight-line distance)
        /// This is used if both Google APIs fail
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